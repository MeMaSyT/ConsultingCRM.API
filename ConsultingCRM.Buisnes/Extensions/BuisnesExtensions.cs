using ConsultingCRM.Buisnes.PipelineBehaviours;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ConsultingCRM.DataAccess.Extensions;
using ConsultingCRM.Infrastructure.Extensions;
using ConsultingCRM.Buisnes.Features.Project;
using ConsultingCRM.Buisnes.Features.User;
using ConsultingCRM.Buisnes.Features.Task;

namespace ConsultingCRM.Buisnes.Extensions
{
    public static class BuisnesExtensions
    {
        public static IServiceCollection AddBuisnesExtensions(this IServiceCollection services, IConfiguration configuration)
        {
            //Other program layers
            services.AddAuth(configuration);
            services.AddDataAccessExtensions(configuration);
            services.AddBackgroundServices(configuration);
            //

            //validator
            services.AddValidatorsFromAssembly(typeof(BuisnesExtensions).Assembly);

            //mapping
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProject>();
                cfg.AddProfile<MappingUser>();
                cfg.AddProfile<MappingTask>();
            });

            //mediatr
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(BuisnesExtensions).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
            });

            return services;
        }
    }
}
