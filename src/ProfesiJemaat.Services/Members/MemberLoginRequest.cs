using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Services.Members;

public sealed record MemberLoginRequest(
    [Required, StringLength(200)] string Identifier,
    [Required, StringLength(20)] string Code);
