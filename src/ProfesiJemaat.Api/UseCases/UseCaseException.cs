namespace ProfesiJemaat.Api.UseCases;

public sealed class UseCaseException(UseCaseErrorKind kind, string code, string message) : Exception(message)
{
    public UseCaseErrorKind Kind { get; } = kind;

    public string Code { get; } = code;
}
