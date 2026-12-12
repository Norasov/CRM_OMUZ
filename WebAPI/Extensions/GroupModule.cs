using Application.Interfaces;
using Application.Services;
using Application.Validators.Group;
using FluentValidation;
using Infrastructure.Repositories;

namespace WebAPI.Extensions;

public static class GroupModule
{
    public static IServiceCollection AddGroupModule(this IServiceCollection services)
    {
        services.AddScoped<IStudentGroupRepository, StudentGroupRepository>();
        services.AddScoped<IStudentGroupService, StudentGroupService>();
        
        services.AddScoped<IGroupRepository, GroupRepository>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddValidatorsFromAssemblyContaining<CreateGroupDtoValidators>();
        return services;
    }
}