using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerece_Application
{
    public static class ApplicationServiceRegister
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { } ,typeof(ApplicationServiceRegister).Assembly);
            return services;
        }
    }
}
