using Application.Interfaces;
using Application.Services;
using Infrastructure.Repositories;

namespace WebAPI.Extensions;

public static class GroupModule
{
    public static IServiceCollection AddGroupModule(this IServiceCollection services)
    {
        services.AddScoped<IStudentGroupRepository, StudentGroupRepository>();
        services.AddScoped<IStudentGroupService, StudentGroupService>();
        return services;
    }
}