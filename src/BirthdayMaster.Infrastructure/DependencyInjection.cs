using BirthdayMaster.Application.Services;
using BirthdayMaster.Infrastructure.Data;
using BirthdayMaster.Infrastructure.Mapping;
using BirthdayMaster.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BirthdayMaster.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Dedicated key avoids clashing with a machine-level "Default" SQL Server connection string.
        var connectionString = configuration.GetConnectionString("Sqlite")
            ?? "Data Source=birthdaymaster.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<EntityDtoMapper>();
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IBirthdayQueryService, BirthdayQueryService>();
        services.AddScoped<IGiftIdeaService, GiftIdeaService>();
        services.AddScoped<IReminderSettingService, ReminderSettingService>();

        return services;
    }
}
