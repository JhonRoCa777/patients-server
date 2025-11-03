using Application.Ports.Input;
using Application.Ports.Output;
using Application.Services;
using Domain.Entities;
using Infrastructure.Adapters;

namespace Infrastructure.Config
{
    public static class Builder_DependencyInjection
    {
        public static IServiceCollection AddDependencyInjectionService(this IServiceCollection services, IConfiguration configuration)
        {
            // Utils
            services.AddSingleton(configuration.GetSection("JwtSettings").Get<JwtSettingsDTO>()!);
            services.AddSingleton<IJwtRepository, JwtRepository>();

            // Services
            services.AddScoped<IDocumentTypeService, DocumentTypeService>();
            services.AddScoped<IPatientService, PatientService>();

            // Repository
            services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();

            return services;
        }
    }
}
