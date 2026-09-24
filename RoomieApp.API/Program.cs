using RoomieApp.Model.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositories, så controllerne kan få dem ind i deres constructor
builder.Services.AddScoped<TenantRepository>();
builder.Services.AddScoped<ChoreRepository>();
builder.Services.AddScoped<ScheduleRepository>();
builder.Services.AddScoped<OverviewRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
