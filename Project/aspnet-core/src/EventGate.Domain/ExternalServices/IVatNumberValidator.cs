using System.Threading.Tasks;

namespace EventGate.ExternalServices;

/// <summary>
/// Result of VAT number validation from ZATCA API.
/// </summary>
public class VatValidationResult
{
    /// <summary>
    /// Indicates whether the VAT number is valid and active.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// The company name registered with this VAT number.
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
/// Service for validating VAT registration numbers with ZATCA (Zakat, Tax and Customs Authority) API.
/// </summary>
public interface IVatNumberValidator
{
    /// <summary>
    /// Validates a VAT registration number against ZATCA database.
    /// </summary>
    /// <param name="vatNumber">The 15-digit VAT number to validate.</param>
    /// <returns>Validation result containing status and company details.</returns>
    Task<VatValidationResult> ValidateAsync(string vatNumber);
}
