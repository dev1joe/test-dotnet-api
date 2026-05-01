using HashidsNet;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TestDotnetAPI.Data;
using TestDotnetAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection"))
);

// TODO: generate and get salt from config file
var hashids = new Hashids("", 8);
builder.Services.AddSingleton<IHashids>(hashids);

// using scoped instead of singleton because database connection is not thread safe and memory management
builder.Services.AddScoped<ICharacterService, CharacterService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();