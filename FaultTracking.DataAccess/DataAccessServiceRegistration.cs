using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using FaultTracking.DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace FaultTracking.DataAccess;

public static class DataAccessServiceRegistration
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDataLayer(connectionString);

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IFaultRepository, FaultRepository>();
        services.AddScoped<IInterventionRepository, InterventionRepository>();

        return services;
    }
}
