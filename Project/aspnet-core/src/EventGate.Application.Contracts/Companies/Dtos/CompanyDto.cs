using System;
using EventGate.Enums;
using Volo.Abp.Application.Dtos;

namespace EventGate.Companies.Dtos;

/// <summary>
/// DTO for company information output.
/// </summary>
public class CompanyDto : EntityDto<Guid>
{
    /// <summary>
    /// Associated Identity User ID.
    /// </summary>
    public Guid IdentityUserId { get; set; }

    /// <summary>
    /// Company name.
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// Commercial Registration number.
    /// </summary>
    public string CommercialRegistrationNumber { get; set; }

    /// <summary>
    /// VAT registration number.
    /// </summary>
    public string VatNumber { get; set; }

    /// <summary>
    /// Type of company entity.
    /// </summary>
    public CompanyType CompanyType { get; set; }

    /// <summary>
    /// Industry sector.
    /// </summary>
    public string Industry { get; set; }

    /// <summary>
    /// Physical address.
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// City location.
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Contact person name.
    /// </summary>
    public string ContactPersonName { get; set; }

    /// <summary>
    /// Contact person title.
    /// </summary>
    public string ContactPersonTitle { get; set; }

    /// <summary>
    /// Contact person phone.
    /// </summary>
    public string ContactPersonPhone { get; set; }

    /// <summary>
    /// Current verification status.
    /// </summary>
    public CompanyVerificationStatus VerificationStatus { get; set; }

    /// <summary>
    /// Whether the company account is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Company creation time.
    /// </summary>
    public DateTime CreationTime { get; set; }
}
