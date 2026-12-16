using ProfesiJemaat.Services.Members;

namespace ProfesiJemaat.Services.Registration;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken);

    Task<MemberIdentity> VerifyAsync(int profileId, string code, CancellationToken cancellationToken);
}
