using Microsoft.EntityFrameworkCore;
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
builder.Services.AddScoped<ICommandHandler<ExecuteMonitorCommand, ExecuteMonitorResult>, ExecuteMonitorCommandHandler>();
builder.Services.AddScoped<UptimeKumaService>();
builder.Services.AddScoped<ExecutionFactory>();
builder.Services.AddKeyedScoped<IMonitorExecutor<PingMonitorConfiguration>, PingMonitorExecutor>("ping");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
