using CodeMag_Project.Application.Interfaces;
using CodeMag_Project.Application.Services;
using CodeMag_Project.Infrastructure.Data;
using CodeMag_Project.Infrastructure.Repositories;
using CodeMag_Project.Infrastructure.Simulators;
using CodeMag_Project.WebAPI.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Dependency Injection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IGs1Service, Gs1Service>();
builder.Services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
builder.Services.AddScoped<WorkOrderService>();

// Simulators
builder.Services.AddScoped<IPrinterService, PrinterSimulator>();
builder.Services.AddScoped<ICameraService, CameraSimulator>();
builder.Services.AddScoped<IPlcService, PlcSimulator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global Exception Handler
app.UseGlobalExceptionHandler();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
