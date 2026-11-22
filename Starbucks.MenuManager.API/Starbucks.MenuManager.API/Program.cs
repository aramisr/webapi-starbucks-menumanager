using Starbucks.MenuManager.API.Extensions;
using Starbucks.MenuManager.API.Application;
using Starbucks.MenuManager.API.Persistence;
using Core.Mappy.Interfaces;
using Core.Mappy.Extensions;
using Starbucks.MenuManager.API.Application.Categories.DTOs;
using Starbucks.MenuManager.API.Middleware;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);
var environment = builder.Environment;

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

// configure the Http request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Menu Manager API v1");
    });
}

var mapper = app.Services.GetRequiredService<IMapper>();
mapper.RegisterMappings(typeof(CategoryMappingProfile).Assembly);
await app.ApplyMigration(environment);

// Configure the HTTP request pipeline. 

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.Run();
