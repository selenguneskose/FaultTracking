using FaultTracking.Business.Interfaces;
using FaultTracking.Business.Security;
using FaultTracking.Business.Services;
using FaultTracking.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace FaultTracking.Business;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessLayer(
        this IServiceCollection services, string connectionString, JwtSettings jwtSettings)
    {
        services.AddDataAccessLayer(connectionString);

        services.AddSingleton(jwtSettings);
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, TokenService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IFaultService, FaultService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IInterventionService, InterventionService>();
        services.AddScoped<IDispatchService, DispatchService>();

        return services;
    }
}
