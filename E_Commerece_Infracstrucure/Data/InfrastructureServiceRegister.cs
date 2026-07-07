using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerece_Domain.Contract;
using E_Commerece_Infracstrucure.DataSeeding;
using E_Commerece_Infracstrucure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerece_Infracstrucure.Data;


   public static class InfrastructureServiceRegister

   {

   public static IServiceCollection AddInfrastructureService(
        this IServiceCollection services,

        IConfiguration configuration)

    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddDbContext<StoreDbContext>(option =>
        {
            option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        });
        services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}


