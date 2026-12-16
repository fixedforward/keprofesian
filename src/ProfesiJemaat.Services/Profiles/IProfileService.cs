namespace ProfesiJemaat.Services.Profiles;

public interface IProfileService
{
    Task<IReadOnlyList<ProfileCard>> SearchAsync(string? q, string? category, CancellationToken cancellationToken);
}
