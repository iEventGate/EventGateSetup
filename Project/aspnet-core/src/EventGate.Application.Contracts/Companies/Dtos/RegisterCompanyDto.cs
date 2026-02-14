using System.ComponentModel.DataAnnotations;
using EventGate.Enums;

namespace EventGate.Companies.Dtos;

/// <summary>
/// DTO for company registration request.
/// </summary>
public class RegisterCompanyDto
{
    // Basic Information Section

    /// <summary>
    /// Company email address (will be used for login).
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters")]
    public string Email { get; set; }

    /// <summary>
    /// Account password.
    /// </summary>
    [Required(ErrorMessage = "Password is required")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 128 characters")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character")]
    public string Password { get; set; }

    /// <summary>
    /// Company phone number (Saudi format: +966XXXXXXXXX).
    /// </summary>
    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^\+966[1-9]\d{8}$", ErrorMessage = "Phone must be in Saudi format: +966XXXXXXXXX")]
    public string Phone { get; set; }

    // Company Details Section

    /// <summary>
    /// Legal company name.
    /// </summary>
    [Required(ErrorMessage = "Company name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 200 characters")]
    public string CompanyName { get; set; }

    /// <summary>
    /// Commercial Registration number (10 digits).
    /// </summary>
    [Required(ErrorMessage = "Commercial Registration number is required")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "CR number must be exactly 10 digits")]
    public string CommercialRegistrationNumber { get; set; }

    /// <summary>
    /// VAT registration number (15 digits).
    /// </summary>
    [Required(ErrorMessage = "VAT number is required")]
    [RegularExpression(@"^\d{15}$", ErrorMessage = "VAT number must be exactly 15 digits")]
    public string VatNumber { get; set; }

    /// <summary>
    /// Type of company entity.
    /// </summary>
    [Required(ErrorMessage = "Company type is required")]
    public CompanyType CompanyType { get; set; }

    /// <summary>
    /// Industry sector.
    /// </summary>
    [Required(ErrorMessage = "Industry is required")]
    [StringLength(100, ErrorMessage = "Industry cannot exceed 100 characters")]
    public string Industry { get; set; }

    /// <summary>
    /// Physical address (max 500 characters).
    /// </summary>
    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Address must be between 10 and 500 characters")]
    public string Address { get; set; }

    /// <summary>
    /// City location.
    /// </summary>
    [Required(ErrorMessage = "City is required")]
    [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    public string City { get; set; }

    // Contact Information Section

    /// <summary>
    /// Name of the primary contact person.
    /// </summary>
    [Required(ErrorMessage = "Contact person name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Contact name must be between 2 and 100 characters")]
    public string ContactPersonName { get; set; }

    /// <summary>
    /// Title/position of the contact person.
    /// </summary>
    [Required(ErrorMessage = "Contact person title is required")]
    [StringLength(100, ErrorMessage = "Contact title cannot exceed 100 characters")]
    public string ContactPersonTitle { get; set; }

    /// <summary>
    /// Phone number of the contact person (Saudi format).
    /// </summary>
    [Required(ErrorMessage = "Contact phone is required")]
    [RegularExpression(@"^\+966[1-9]\d{8}$", ErrorMessage = "Contact phone must be in Saudi format: +966XXXXXXXXX")]
    public string ContactPersonPhone { get; set; }

    // Legal Acceptance

    /// <summary>
    /// User accepted terms and conditions.
    /// </summary>
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms and conditions")]
    public bool AcceptedTerms { get; set; }

    /// <summary>
    /// User accepted privacy policy.
    /// </summary>
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the privacy policy")]
    public bool AcceptedPrivacy { get; set; }
}
