using Seedling.Endpoints;
using Microsoft.EntityFrameworkCore;
using Seedling.Data;
using System.ComponentModel.DataAnnotations;
using SeedlingValidators;
using Seedling.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Procure por uma linha parecida com essa no seu Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); 

builder.Services.AddScoped<UpdateSeedlingValidators>();
builder.Services.AddScoped<CreateSeedlingValidator>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization();

var app = builder.Build();


app.MapSeedlingEndpoint();





app.Run();

