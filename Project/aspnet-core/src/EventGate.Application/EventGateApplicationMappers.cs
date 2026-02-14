using EventGate.Companies.Dtos;
using EventGate.Entities.Companies;

namespace EventGate;

/// <summary>
/// Manual mappers for EventGate application.
/// </summary>
public static class EventGateApplicationMappers
{
    /// <summary>
    /// Maps Company entity to CompanyDto.
    /// </summary>
    public static CompanyDto MapToDto(this Company company)
    {
        return new CompanyDto
        {
            Id = company.Id,
            IdentityUserId = company.IdentityUserId,
            CompanyName = company.CompanyName,
            CommercialRegistrationNumber = company.CommercialRegistrationNumber,
            VatNumber = company.VatNumber,
            CompanyType = company.CompanyType,
            Industry = company.Industry,
            Address = company.Address,
            City = company.City,
            ContactPersonName = company.ContactPersonName,
            ContactPersonTitle = company.ContactPersonTitle,
            ContactPersonPhone = company.ContactPersonPhone,
            VerificationStatus = company.VerificationStatus,
            IsActive = company.IsActive,
            CreationTime = company.CreationTime
        };
    }
}

