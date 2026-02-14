namespace EventGate.Companies.Dtos;

/// <summary>
/// Result of CR validation from external service.
/// </summary>
public class CrValidationResultDto
{
    /// <summary>
    /// Whether the CR number is valid.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Company name from MOC registry.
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
