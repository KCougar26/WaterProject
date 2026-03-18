using Microsoft.EntityFrameworkCore;
using WaterProject.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<WaterDbContext>(options => 
    options.UseSqlite(builder.Configuration.GetConnectionString("WaterProjectConnection")));

// It's often cleaner to define the policy here, but inline is fine too
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// FIX 1: Corrected spelling to UseCors
// FIX 2: Added AllowAnyMethod and AllowAnyHeader for smoother development
app.UseCors(x => x
    .WithOrigins("http://localhost:3000")
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();