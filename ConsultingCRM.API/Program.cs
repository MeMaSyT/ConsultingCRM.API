using ConsultingCRM.API.Extensions;
using ConsultingCRM.Buisnes.Extensions;
using ConsultingCRM.Buisnes.Middlewares;
using ConsultingCRM.DataAccess;
using ConsultingCRM.Infrastructure.BackgroundServices;
using Hangfire;
using Serilog;
using Serilog.Events;
using System.Text.Json.Serialization;

namespace ConsultingCRM.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var services = builder.Services;
            var configuration = builder.Configuration;

            builder.Host.UseSerilog((context, config) =>
            {
                config.WriteTo.Console()
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Hangfire", LogEventLevel.Error)
                    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day);
            });

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                }); ;

            services.AddSwagger();

            services.AddBuisnesExtensions(configuration);

            var app = builder.Build();

            app.UseSerilogRequestLogging(options =>
            {
                options.GetLevel = (httpContext, elapsed, ex) =>
                {
                    if (httpContext.Request.Path.StartsWithSegments("/api"))
                    {
                        return ex != null ? LogEventLevel.Error : LogEventLevel.Information;
                    }
                    return LogEventLevel.Verbose;
                };
            });

            //DB migrations and seed data
            using (var scope = app.Services.CreateScope())
            {
                await DbActivator.Activate(scope.ServiceProvider);
            }

            app.UseMiddleware<ErrorHandlingMiddleware>();

            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = []
            });
            RecurringJob.AddOrUpdate<ITaskOverdueService>(
                "check-overdue-tasks",
                service => service.FindAndFixUncheckedOverdueTasks(),
                "*/15 * * * * *",
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Utc
                });

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
