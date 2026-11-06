using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Api.Admin;

public sealed record LoginRequest(
    [Required] string Email,
    [Required] string Password);
