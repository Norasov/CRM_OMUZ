using Application.Common;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Auth;
using Infrastructure.Data;
using Infrastructure.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(o =>
            o.UseNpgsql(config.GetConnectionString("Default")));

        services.AddIdentityCore<AppUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 6;
                o.Password.RequireDigit = true;
                o.Password.RequireLowercase = false;
                o.Password.RequireUppercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(config.GetSection("Jwt"));
        services.Configure<EmailSettings>(config.GetSection("Email"));
        services.Configure<AppSettings>(config.GetSection("App"));

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IEmailSender, SmtpEmailSender>();

        services.AddScoped<IEmailQueue, EmailQueue>();
        services.AddHostedService<EmailSenderWorker>();

        return services;
    }
}
