using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using ProfesiJemaat.Core.Otp;
using ProfesiJemaat.Services.Admin;
using ProfesiJemaat.Services.MasterList;
using ProfesiJemaat.Services.Members;
using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Otp.Email;
using ProfesiJemaat.Services.Otp.Sms;
using ProfesiJemaat.Services.Profiles;
using ProfesiJemaat.Services.Registration;
using Resend;

namespace ProfesiJemaat.Services;

public static class ServicesServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IMasterListService, MasterListService>();
        services.AddScoped<IMemberAuthService, MemberAuthService>();
        services.AddScoped<IMyProfileService, MyProfileService>();
        services.AddOtp(configuration);
        return services;
    }

    private static void AddOtp(this IServiceCollection services, IConfiguration configuration)
    {
        var resendSection = configuration.GetSection(ResendOptions.SectionName);

        services.AddOptions<ResendOptions>().Bind(resendSection);
        services.AddOptions<OtpOptions>().Bind(configuration.GetSection(OtpOptions.SectionName)).ValidateOnStart();
        services.AddSingleton<IValidateOptions<OtpOptions>, OtpOptionsValidator>();

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<OneTimeCode>, PasswordHasher<OneTimeCode>>();
        services.AddScoped<IOtpService, OtpService>();

        services.AddResend(options => options.ApiToken = resendSection[nameof(ResendOptions.ApiKey)] ?? string.Empty);
        services.AddScoped<EmailOtpSender>();
        services.AddScoped<SmsOtpSender>();
        services.AddScoped<IOtpSender>(provider =>
            provider.GetRequiredService<IOptions<OtpOptions>>().Value.Channel switch
            {
                OtpChannel.Email => provider.GetRequiredService<EmailOtpSender>(),
                OtpChannel.Sms => provider.GetRequiredService<SmsOtpSender>(),
                var channel => throw new InvalidOperationException($"Unknown Otp:Channel {channel}."),
            });
    }
}
