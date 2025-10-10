// ============================================================================
// File: Program.cs
// Description: Application entry point and configuration (root level)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Application.Services;
using EVChargingSystem.Infrastructure.Persistence;
using EVChargingSystem.Infrastructure.Repositories;
using EVChargingSystem.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// MongoDB Settings
var mongoSettings = new MongoDbSettings
{
    ConnectionString = builder.Configuration["DatabaseSettings:ConnectionString"]!,
    DatabaseName = builder.Configuration["DatabaseSettings:DatabaseName"]!
};
builder.Services.AddSingleton(new MongoDbContext(mongoSettings));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IStationRepository, StationRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// JWT
var jwtKey = builder.Configuration["Jwt:Key"];
builder.Services.AddSingleton(new JwtTokenGenerator(jwtKey!));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
