using System.Threading.Tasks;

namespace EventGate.ExternalServices;

/// <summary>
/// Result of commercial registration validation from MOC API.
/// </summary>
public class CrValidationResult
{
    /// <summary>
    /// Indicates whether the CR number is valid and active.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// The company name registered with this CR number.
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// Error message if validation failed.
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// Additional details from the validation service.
    /// </summary>
    public string Details { get; set; }
}

/// <summary>
/// Service for validating commercial registration numbers with MOC (Ministry of Commerce) API.
/// </summary>
public interface ICommercialRegistrationValidator
{
    /// <summary>
    /// Validates a commercial registration number against MOC database.
    /// </summary>
    /// <param name="crNumber">The 10-digit CR number to validate.</param>
    /// <returns>Validation result containing status and company details.</returns>
    Task<CrValidationResult> ValidateAsync(string crNumber);
}
