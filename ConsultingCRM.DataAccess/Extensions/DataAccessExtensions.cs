using ConsultingCRM.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultingCRM.DataAccess.Extensions
{
    public static class DataAccessExtensions
    {
        public static IServiceCollection AddDataAccessExtensions(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ConsultingCrmDbContext>(
                options =>
                {
                    options.UseNpgsql(configuration.GetConnectionString(nameof(ConsultingCrmDbContext)));
                });

            //Repositories
            services.AddScoped<IUsersRepository, UsersRepository>();
            services.AddScoped<ITasksRepository, TasksRepository>();
            services.AddScoped<IProjectsRepository, ProjectsRepository>();

            return services;
        }
    }
}
