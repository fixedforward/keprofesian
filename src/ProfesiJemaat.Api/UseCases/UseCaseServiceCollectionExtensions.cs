using ProfesiJemaat.Api.UseCases.Admin;
using ProfesiJemaat.Api.UseCases.MasterList;
using ProfesiJemaat.Api.UseCases.Profiles;
using ProfesiJemaat.Api.UseCases.Registration;

namespace ProfesiJemaat.Api.UseCases;

public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<RegisterMemberUseCase>();
        services.AddScoped<SearchProfilesUseCase>();
        services.AddScoped<GetAdminProfilesUseCase>();
        services.AddScoped<RemoveProfileUseCase>();
        services.AddScoped<VerifyAdminLoginUseCase>();
        services.AddScoped<ImportMasterListUseCase>();
        return services;
    }
}
