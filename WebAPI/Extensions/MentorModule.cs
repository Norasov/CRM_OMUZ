using Application.Interfaces;
using Application.Services;
using Infrastructure.Repositories;

namespace WebAPI.Extensions;

public static class MentorModule
{
    public static IServiceCollection AddMentorModule(this IServiceCollection services)
    {
        services.AddScoped<IMentorRepository, MentorRepository>();
        services.AddScoped<IMentorService, MentorService>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        return services;
    }
}
