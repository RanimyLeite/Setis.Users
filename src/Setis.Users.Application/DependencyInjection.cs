using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Setis.Users.Application.DTOs;
using Setis.Users.Application.Interfaces;
using Setis.Users.Application.Services;
using Setis.Users.Application.Validators;

namespace Setis.Users.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<UpdateUserRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();
        return services;
    }
}
