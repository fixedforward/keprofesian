namespace ProfesiJemaat.Common.Errors;

public sealed class ServiceException(ServiceErrorKind kind, string code, string message) : Exception(message)
{
    public ServiceErrorKind Kind { get; } = kind;

    public string Code { get; } = code;
}
