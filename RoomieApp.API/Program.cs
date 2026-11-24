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
var key = builder.Configuration["Jwt:Key"];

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
