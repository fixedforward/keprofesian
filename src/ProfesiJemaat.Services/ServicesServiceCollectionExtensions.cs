using Microsoft.Extensions.DependencyInjection;
using ProfesiJemaat.Services.Admin;
using ProfesiJemaat.Services.MasterList;
using ProfesiJemaat.Services.Profiles;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Services;

public static class ServicesServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IMasterListService, MasterListService>();
        return services;
    }
}
