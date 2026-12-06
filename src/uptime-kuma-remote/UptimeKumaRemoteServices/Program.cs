using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Commands;
using UptimeKumaRemoteServices.Common;
using UptimeKumaRemoteServices.Logging;
using UptimeKumaRemoteServices.Messaging;
using UptimeKumaRemoteServices.MonitorExecutors;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.Services;
using UptimeKumaRemoteServices.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Captures every log entry emitted since the process started (bounded, see ConsoleLog:MaxEntries)
// so the UI's console log page can show server activity without a separate log shipping setup.
builder.Services.AddSingleton<InMemoryConsoleLogRepository>();
builder.Services.AddSingleton<ILoggerProvider>(sp => new InMemoryLoggerProvider(sp.GetRequiredService<InMemoryConsoleLogRepository>()));

// Browser clients (e.g. the UI) are only allowed from origins listed in "Cors:AllowedOrigins";
// with none configured, the policy allows nothing, which is the safe default.
var corsAllowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredOrigins", policy =>
    {
        if (corsAllowedOrigins.Length > 0)
        {
            // AllowCredentials is required for the dashboard's SignalR connection to negotiate
            // cross-origin (its fallback transports send cookies); harmless for the plain REST
            // calls the rest of the UI makes.
            policy.WithOrigins(corsAllowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        }
    });
});

var connectionString = builder.Configuration.GetConnectionString("MonitorDb")
    ?? throw new InvalidOperationException("ConnectionStrings:MonitorDb must be configured.");
builder.Services.AddDbContext<MonitorDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<MonitorRepository>();
builder.Services.AddScoped<MonitorUnitOfWork>();
builder.Services.AddScoped<ScheduleRepository>();
builder.Services.AddScoped<ScheduleUnitOfWork>();
builder.Services.AddScoped<ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult>, ExecuteMonitorCommandHandler>();
builder.Services.AddHttpClient<UptimeKumaService>();
builder.Services.AddScoped<ExecutionFactory>();
builder.Services.AddHostedService<MonitorSchedulerBackgroundService>();

// RabbitMQ pub/sub, used to (a) wake the scheduler immediately on a schedule change instead of
// waiting out its poll interval, and (b) feed the realtime dashboard. Optional in both
// directions: a down broker degrades to polling-only / a dashboard with no live updates, never
// a startup failure (see RabbitMqPublisher/RabbitMqListener).
builder.Services.AddSignalR();
builder.Services.AddSingleton(sp => new RabbitMqPublisher<ScheduleChangeMessage>(
    sp.GetRequiredService<IConfiguration>(), ScheduleChangeMessage.QueueName, sp.GetRequiredService<ILogger<RabbitMqPublisher<ScheduleChangeMessage>>>()));
builder.Services.AddSingleton(sp => new RabbitMqPublisher<MonitorExecutionMessage>(
    sp.GetRequiredService<IConfiguration>(), MonitorExecutionMessage.QueueName, sp.GetRequiredService<ILogger<RabbitMqPublisher<MonitorExecutionMessage>>>()));
builder.Services.AddSingleton(sp => new RabbitMqListener<ScheduleChangeMessage>(
    sp.GetRequiredService<IConfiguration>(), ScheduleChangeMessage.QueueName, sp.GetRequiredService<ILogger<RabbitMqListener<ScheduleChangeMessage>>>()));
builder.Services.AddSingleton(sp => new RabbitMqListener<MonitorExecutionMessage>(
    sp.GetRequiredService<IConfiguration>(), MonitorExecutionMessage.QueueName, sp.GetRequiredService<ILogger<RabbitMqListener<MonitorExecutionMessage>>>()));
builder.Services.AddHostedService<DashboardBroadcastService>();

// Monitor executors are registered by key from configuration (see "MonitorExecutors" in appsettings.json)
// so adding a new monitor type doesn't require a code change here.
foreach (var executorConfig in builder.Configuration.GetSection("MonitorExecutors").GetChildren())
{
    var key = executorConfig.Key;
    var typeName = executorConfig.Value
        ?? throw new InvalidOperationException($"MonitorExecutors:{key} must specify an executor type name.");

    var executorType = Type.GetType(typeName, throwOnError: true)!;
    if (!typeof(IMonitorExecutor).IsAssignableFrom(executorType))
    {
        throw new InvalidOperationException($"MonitorExecutors:{key} type '{typeName}' does not implement {nameof(IMonitorExecutor)}.");
    }

    builder.Services.AddKeyedScoped(typeof(IMonitorExecutor), key, executorType);
}

var app = builder.Build();

// EF.IsDesignTime is true while running `dotnet ef` tooling (e.g. `migrations add`), which builds
// this same Program.cs up to app.Run() but shouldn't connect to a real database.
if (!EF.IsDesignTime)
{
    using var migrationScope = app.Services.CreateScope();
    migrationScope.ServiceProvider.GetRequiredService<MonitorDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("ConfiguredOrigins");

app.UseAuthorization();

app.MapControllers();
app.MapHub<DashboardHub>("/hubs/dashboard");

app.Run();
