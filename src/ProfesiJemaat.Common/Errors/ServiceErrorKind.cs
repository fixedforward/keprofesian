namespace ProfesiJemaat.Common.Errors;

public enum ServiceErrorKind
{
    InvalidInput,
    Unauthorized,
    NotFound,
    Conflict,
    RuleViolation,
    TooManyRequests,
}
