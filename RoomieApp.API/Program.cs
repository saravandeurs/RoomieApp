using RoomieApp.Model.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositories, so the controllers can get them in their constructor
builder.Services.AddScoped<HouseholdRepository>();
builder.Services.AddScoped<TenantRepository>();
builder.Services.AddScoped<ChoreRepository>();
builder.Services.AddScoped<ScheduleRepository>();
builder.Services.AddScoped<OverviewRepository>();

// JWT authentication (Lecture 10, slide 15)
// The signing key is never stored in the repository: locally it comes from User Secrets,
// on a server it would come from an environment variable.
var key = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(key))
{
    if (builder.Environment.IsDevelopment())
    {
        // Development only: create a random key for this run, so the app also starts without it.
        // Tokens stop working when the API restarts, so you simply log in again.
        key = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
        builder.Configuration["Jwt:Key"] = key;
    }
    else
    {
        throw new InvalidOperationException("Jwt:Key is missing. Set it as an environment variable or with dotnet user-secrets.");
    }
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!))
    };
});

builder.Services.AddScoped<AuthRepository, AuthRepository>();

// Allow the Angular dev server (localhost:4200) to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularDev");

// 1. Authentication (validates JWT)
app.UseAuthentication();

// 2. Authorization (checks [Authorize] attributes)
app.UseAuthorization();

// 3. Controllers should run AFTER auth
app.MapControllers();

// Fallback support (Lecture 10, slide 32)
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();

// Makes Program visible to the integration tests (WebApplicationFactory<Program>)
public partial class Program { }
