
using System.Text;
using gas_meter_backend.Authentication;
using gas_meter_backend.Data;
using gas_meter_backend.Repositories;
using gas_meter_backend.Repositories.Interfaces;
using gas_meter_backend.Services;
using gas_meter_backend.Services.Interfaces;
using gas_meter_backend.Middleware;
using gas_meter_backend.Repositories.Authentication;
using gas_meter_backend.Services.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register Database Connection Factory
builder.Services.AddSingleton<DbConnectionFactory>();

// Dashboard Repository and Service
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Consumer Repository and Service
builder.Services.AddScoped<IConsumerRepository, ConsumerRepository>();
builder.Services.AddScoped<IConsumerService, ConsumerService>();

// Reports Repository and Service
builder.Services.AddScoped<IReportsRepository, ReportsRepository>();
builder.Services.AddScoped<IReportsService, ReportsService>();

// Admin Authentication Repository
builder.Services.AddScoped<IAdminAuthRepository,AdminAuthRepository>();

// Admin Authentication Service
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();

// Global Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Read JWT settings
var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<TokenSettings>()
    ?? throw new InvalidOperationException(
        "JwtSettings configuration is missing.");

// Validate JWT configuration
if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
    string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    jwtSettings.ExpiryInMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT configuration is incomplete or invalid.");
}

// Register JWT settings
builder.Services.AddSingleton(jwtSettings);

// Configure JWT Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });

// Register Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Global Exception Middleware
app.UseExceptionHandler();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Authentication must run before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
