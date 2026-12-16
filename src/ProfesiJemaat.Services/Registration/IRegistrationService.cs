namespace ProfesiJemaat.Services.Registration;

public interface IRegistrationService
{
    Task<RegistrationResponse> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken);
}
