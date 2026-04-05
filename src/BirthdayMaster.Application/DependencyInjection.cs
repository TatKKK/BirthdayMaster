using BirthdayMaster.Application.Services;
using BirthdayMaster.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BirthdayMaster.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IBirthdayCalculationService, BirthdayCalculationService>();
        services.AddValidatorsFromAssemblyContaining<CreatePersonRequestValidator>();
        return services;
    }
}
