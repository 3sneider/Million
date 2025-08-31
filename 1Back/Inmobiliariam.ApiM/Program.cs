using Inmobiliariam.Application.Services;
using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using Inmobiliariam.Infrastructure.Models;
using Inmobiliariam.Infrastructure.Repositories;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var mongoConfig = builder.Configuration.GetSection("Mongo");
        builder.Services.AddSingleton<IMongoClient>(sp =>
        {
            var connStr = mongoConfig["ConnectionString"];
            return new MongoClient(connStr);
        });

        builder.Services.AddSingleton<IMongoDatabase>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var database = mongoConfig["Database"];
            return client.GetDatabase(database);
        });


        // Inyección de dependencias
        builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();
        builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();
        builder.Services.AddScoped<IPropertyImageRepository, PropertyImageRepository>();
        builder.Services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();
        builder.Services.AddScoped<PropertyService>();
        builder.Services.AddScoped<OwnerService>();
        builder.Services.AddScoped<TraceService>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy =>
                {
                    policy.WithOrigins("http://localhost:5173") // origen del frontend Vite
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
        });

        builder.Services.AddControllers();        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Inmobiliariam API",
            Version = "v1",
            Description = "API para gestionar propiedades",
            Contact = new OpenApiContact
            {
                Name = "Esneider Espitia",
                Email = "esneider@ejemplo.com"
            }
        }));

        

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inmobiliariam API v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.UseCors("AllowFrontend");

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}