using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Services.Admin;

public sealed record LoginRequest(
    [Required] string Email,
    [Required] string Password);
