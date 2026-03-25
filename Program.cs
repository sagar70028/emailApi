using DotNetEnv;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEmailApi.Context;
using MyEmailApi.Notifications;
using MyEmailApi.Services; // update namespace

var builder = WebApplication.CreateBuilder(args);


// Load .env file
Env.Load();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register custom services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddHostedService<TruncateWorker>();

var app = builder.Build();

// Enable Swagger only in dev mode
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Optional: remove if using HTTP only
// app.UseHttpsRedirection();

// Map controllers (important)
app.MapControllers();

app.Run();
