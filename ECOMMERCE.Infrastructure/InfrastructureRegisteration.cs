using ECOMMERCE.Core.Interfaces;
using ECOMMERCE.Infrastructure.Data;
using ECOMMERCE.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOMMERCE.Infrastructure
{
    public static class InfrastructureRegisteration
    {
        public static IServiceCollection InfrastructureConfigration(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepositry<>), typeof(GenericRepositry<>));
            //services.AddScoped(typeof(ICategoryRepositry),typeof(CategoryRepositry));
            //services.AddScoped<IProductRepository, ProductRepository>();
            //services.AddScoped<ImageRepository, ImageRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //apply dbcontext

            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("cs"));
            }
            );
         
            return services;
        }

    }
}
