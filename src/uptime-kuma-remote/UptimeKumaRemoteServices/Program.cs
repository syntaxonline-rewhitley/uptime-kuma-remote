using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UptimeKumaRemoteServices.Abstractions;
using UptimeKumaRemoteServices.Commands;
using UptimeKumaRemoteServices.Common;
using UptimeKumaRemoteServices.MonitorExecutors;
using UptimeKumaRemoteServices.Repository;
using UptimeKumaRemoteServices.Services;
using UptimeKumaRemoteServices.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Data is lost on restart; swap UseInMemoryDatabase for a durable provider (e.g. UseSqlite) to persist monitors.
builder.Services.AddDbContext<MonitorDbContext>(options => options.UseInMemoryDatabase("monitors"));
builder.Services.AddScoped<MonitorRepository>();
builder.Services.AddScoped<MonitorUnitOfWork>();
builder.Services.AddScoped<ScheduleRepository>();
builder.Services.AddScoped<ScheduleUnitOfWork>();
builder.Services.AddScoped<ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult>, ExecuteMonitorCommandHandler>();
builder.Services.AddHttpClient<UptimeKumaService>();
builder.Services.AddScoped<ExecutionFactory>();
builder.Services.AddHostedService<MonitorSchedulerBackgroundService>();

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
