using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Infarstructure.Abstracts;
using SchoolProject.Infarstructure.InfarstructureBases;
using SchoolProject.Infarstructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infarstructure
{
    public static class ModuleInfarstructureDependencies
    { 

        public static IServiceCollection AddInfarstructureDependencies(this IServiceCollection services)
        {
            services.AddTransient<IStudentRepository, StudentRepository>();
            services.AddTransient(typeof(IGenericRepositoryAsync<>), typeof(GenericRepositoryAsync<>));

            return services;
        }
    }
}
