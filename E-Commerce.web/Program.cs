
using Azure;
using Domain.Contracts;
using E_Commerce.web.Factories;
using E_Commerce.web.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Data;
using Persistence.Repositories;
using Services;
using ServicesAbstraction;
using Shared.ErrorModels;

namespace E_Commerce.web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddWebApplicationServices(builder.Configuration);
        builder.Services.AddApplicationServices(builder.Configuration);
        builder.Services.AddInfrastructureService(builder.Configuration);
        


        var app = builder.Build();
        await app.InitializeDataBaseAsync();
        app.UseCustomExceptionMiddleware();

        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseStaticFiles();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }

  
}