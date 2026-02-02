using AuthService2024328.Application.Interfaces;
using AuthService2024328.Application.Services;
using AuthService2024328.Domain.Interface;
using AuthService2024328.Domain.Interfaces;
using AuthService2024328.Persistence.Data;
using AuthService2024328.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql.Replication;

namespace AuthService2024328.Api.Extensions;

public static class ServiceCollectionExtensions
{
   public static IServiceCollection AddApplicationServices( this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());
 
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository,RoleRepository>();
 
        services.AddHealthChecks();
 
        return services;
       
    }


    public static IServiceCollection addApiDocumentation (this IServiceCollection service)
    {
        service.AddEndpointsApiExplorer();
        service.AddSwaggerGen();

        return service;
    }
        
}