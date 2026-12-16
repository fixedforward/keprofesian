namespace ProfesiJemaat.Api.Common;

public static class AuthRoles
{
    public const string Admin = "Admin";
    public const string Member = "Member";

    public static readonly TimeSpan AdminLifetime = TimeSpan.FromHours(8);
    public static readonly TimeSpan MemberLifetime = TimeSpan.FromDays(30);
}
