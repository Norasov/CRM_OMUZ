using Application.Interfaces;
using Application.Services;
using Infrastructure.Repositories;

namespace WebAPI.Extensions;

public static class StudentModule
{
    public static IServiceCollection AddStudentModule(this IServiceCollection services)
    {
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IStudentService, StudentService>();

        services.AddScoped<ILeadRepository, LeadRepository>();
        services.AddScoped<ILeadService, LeadService>();
        return services;
    }
}