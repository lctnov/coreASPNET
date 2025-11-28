using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DotNetEnv;
using Application.Data;
using Application.Interfaces;
using Infrastructure.Repositories;
using Application.Services;
using Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Load .env
Env.Load();

// === SERVICES ===
builder.Services.AddControllers();

// Database
var connectionString = $"Host={Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost"};" +
                       $"Port={Environment.GetEnvironmentVariable("DB_PORT") ?? "5432"};" +
                       $"Database={Environment.GetEnvironmentVariable("DB_NAME") ?? "vendure"};" +
                       $"Username={Environment.GetEnvironmentVariable("DB_USER") ?? "eazylab"};" +
                       $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "Eazylab123"};";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// JWT
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "LCT24H_6d73d681ed87961b07e4469f3a20f7e5";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // BẮT BUỘC vì dùng httpOnly cookie
    });
});

// DI for Repositories and Services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();


app.UseCors("AllowFrontend");                   
app.UseAuthentication();
app.UseAuthorization();
// app.UseMiddleware<ErrorHandlingMiddleware>();   // middleware

app.MapControllers();

app.Urls.Add("http://localhost:5009");

// Route debug – mở localhost:5009 thấy dòng này hiện lên là biết server chạy
app.MapGet("/", () => "Backend .NET đang chạy ngon lành tại http://localhost:5009 – CORS đã OK!");

app.Run();