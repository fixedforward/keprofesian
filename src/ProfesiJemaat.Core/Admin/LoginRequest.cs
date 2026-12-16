using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Core.Admin;

public sealed record LoginRequest(
    [Required] string Email,
    [Required] string Password);
