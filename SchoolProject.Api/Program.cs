
using Microsoft.EntityFrameworkCore;
using SchoolProject.Infarstructure;
using SchoolProject.Service;
using SchoolProject.Infarstructure.Abstracts;
using SchoolProject.Infarstructure.Data;
using SchoolProject.Infarstructure.Repositories;
using SchoolProject.Core;

namespace SchoolProject.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Connection SQL Server 
            builder.Services.AddDbContext<ApplicationDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("dbcontext"));
            });

            #region dependency injection
            // Registering the infrastructure and service dependencies

            builder.Services.AddInfarstructureDependencies().AddServiceDependencies()
                  .AddCoreDependencies(); 
            #endregion


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
