namespace EventGate.Companies.Dtos;

/// <summary>
/// Result of VAT validation from external service.
/// </summary>
public class VatValidationResultDto
{
    /// <summary>
    /// Whether the VAT number is valid.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Company name from ZATCA registry.
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// Error message if validation failed.
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// Additional details.
    /// </summary>
    public string Details { get; set; }
}
