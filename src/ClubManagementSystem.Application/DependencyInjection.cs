using ClubManagementSystem.Application.Interfaces;
using ClubManagementSystem.Application.Services;
using ClubManagementSystem.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClubManagementSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMemberService, MemberService>();
        services.AddValidatorsFromAssemblyContaining<CreateMemberValidator>();
        return services;
    }
}
