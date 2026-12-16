using Microsoft.Extensions.DependencyInjection;
using ProfesiJemaat.Core.Admin;
using ProfesiJemaat.Core.MasterList;
using ProfesiJemaat.Core.Profiles;
using ProfesiJemaat.Core.Registration;

namespace ProfesiJemaat.Core;

public static class CoreServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IMasterListService, MasterListService>();
        return services;
    }
}
