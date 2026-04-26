using CarrierRates.Api.Middleware;
using CarrierRates.Core.Interfaces;
using CarrierRates.Infrastructure.Adapters;
using CarrierRates.Infrastructure.Data;
using CarrierRates.Infrastructure.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("CarrierRatesDb"));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();

// Dependency Injection
builder.Services.AddScoped<ICarrierManagerService, CarrierManagerService>();
builder.Services.AddScoped<IRateAggregationService, RateAggregationService>();

// Register Carrier Adapters
builder.Services.AddScoped<ICarrierService, UpsCarrierService>();
builder.Services.AddScoped<ICarrierService, FedExCarrierService>();
builder.Services.AddScoped<ICarrierService, DhlCarrierService>();

// Validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

// Seed data for In-Memory Database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
