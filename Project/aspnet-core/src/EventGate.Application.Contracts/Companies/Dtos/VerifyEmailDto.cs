using System.ComponentModel.DataAnnotations;

namespace EventGate.Companies.Dtos;

/// <summary>
/// DTO for email verification request.
/// </summary>
public class VerifyEmailDto
{
    /// <summary>
    /// Email verification token.
    /// </summary>
    [Required]
    public string Token { get; set; }

    /// <summary>
    /// User ID associated with the token.
    /// </summary>
    [Required]
    public string UserId { get; set; }
}
