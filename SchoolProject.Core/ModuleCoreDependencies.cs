using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Infarstructure.Abstracts;
using MediatR;
using SchoolProject.Infarstructure.Repositories;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Internal;

namespace SchoolProject.Core
{
    public static class ModuleCoreDependencies
    {

        public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
        {       //configration mediater
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            //configration Automapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            return services;
        }

    }
}
