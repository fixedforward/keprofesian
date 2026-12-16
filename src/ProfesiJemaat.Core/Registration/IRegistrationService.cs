namespace ProfesiJemaat.Core.Registration;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken);
}
