using ConsultingCRM.Core.Settings;
using ConsultingCRM.Infrastructure.Auth;
using ConsultingCRM.Infrastructure.BackgroundServices;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultingCRM.Infrastructure.Extensions
{
    public static class BackgroundServicesExtensions
    {
        public static IServiceCollection AddBackgroundServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(config =>
                config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(o =>
                {
                    o.UseNpgsqlConnection(configuration.GetConnectionString("HangfireConnection"));
                }));

            services.AddHangfireServer(o =>
            {
                o.WorkerCount = 1;
                o.Queues = ["default", "overdue-check"];
            });

            services.AddScoped<ITaskOverdueService, TaskOverdueService>();

            return services;
        }
    }
}
