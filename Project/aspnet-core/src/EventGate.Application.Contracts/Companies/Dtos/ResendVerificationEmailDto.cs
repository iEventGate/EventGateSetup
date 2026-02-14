using System.ComponentModel.DataAnnotations;

namespace EventGate.Companies.Dtos;

/// <summary>
/// DTO for resending verification email request.
/// </summary>
public class ResendVerificationEmailDto
{
    /// <summary>
    /// Email address to resend verification to.
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}
