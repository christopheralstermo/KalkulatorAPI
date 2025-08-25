using KalkulatorAPI;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Legg til EF Core med MySQL
builder.Services.AddDbContext<CalculatorDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))));

// Legg til CORS-policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", builder =>
    {
        builder.WithOrigins("http://localhost:5173")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

// Konfigurer HTTP-forespørsel pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowVueApp"); // Aktiver CORS før endepunkter

// API-endepunkter
app.MapPost("/api/calculations", async ([FromBody] Calculation calculation, CalculatorDbContext db) =>
{
    db.Calculations.Add(calculation);
    await db.SaveChangesAsync();
    return Results.Created($"/api/calculations/{calculation.Id}", calculation);
});

app.MapGet("/api/calculations", async (CalculatorDbContext db) =>
{
    return await db.Calculations.ToListAsync();
});

app.Run();