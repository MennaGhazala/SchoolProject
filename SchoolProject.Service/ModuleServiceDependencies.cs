using Microsoft.Extensions.DependencyInjection;
using SchoolProject.Infarstructure.Abstracts;
using SchoolProject.Infarstructure.Repositories;
using SchoolProject.Service.Abstracts;
using SchoolProject.Service.Implementions;

namespace SchoolProject.Service
{
    public static class ModuleServiceDependencies
    {
        public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
        {
            services.AddTransient<IStudentService, StudentService>();

            return services;
        }

    }
}
