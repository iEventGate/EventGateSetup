using System;
using EventGate.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace EventGate.Entities.Companies;

/// <summary>
/// Represents a company registered on the EventGate platform.
/// This is the aggregate root for company-related operations.
/// </summary>
public class Company : FullAuditedAggregateRoot<Guid>
{
    /// <summary>
    /// Reference to the associated IdentityUser account.
    /// </summary>
    public Guid IdentityUserId { get; private set; }

    /// <summary>
    /// The legal name of the company.
    /// </summary>
    public string CompanyName { get; private set; }

    /// <summary>
    /// Commercial Registration number (10 digits).
    /// </summary>
    public string CommercialRegistrationNumber { get; private set; }

    /// <summary>
    /// VAT registration number (15 digits).
    /// </summary>
    public string VatNumber { get; private set; }

    /// <summary>
    /// Type of company entity.
    /// </summary>
    public CompanyType CompanyType { get; private set; }

    /// <summary>
    /// Industry sector of the company.
    /// </summary>
    public string Industry { get; private set; }

    /// <summary>
    /// Physical address of the company (max 500 characters).
    /// </summary>
    public string Address { get; private set; }

    /// <summary>
    /// City where the company is located.
    /// </summary>
    public string City { get; private set; }

    /// <summary>
    /// Name of the primary contact person.
    /// </summary>
    public string ContactPersonName { get; private set; }

    /// <summary>
    /// Title/position of the contact person.
    /// </summary>
    public string ContactPersonTitle { get; private set; }

    /// <summary>
    /// Phone number of the contact person (Saudi format: +966XXXXXXXXX).
    /// </summary>
    public string ContactPersonPhone { get; private set; }

    /// <summary>
    /// Current verification status of the company.
    /// </summary>
    public CompanyVerificationStatus VerificationStatus { get; private set; }

    /// <summary>
    /// Indicates whether the company account is active.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Private parameterless constructor for ORM.
    /// </summary>
    private Company()
    {
    }

    /// <summary>
    /// Creates a new company instance.
    /// </summary>
    internal Company(
        Guid id,
        Guid identityUserId,
        string companyName,
        string commercialRegistrationNumber,
        string vatNumber,
        CompanyType companyType,
        string industry,
        string address,
        string city,
        string contactPersonName,
        string contactPersonTitle,
        string contactPersonPhone)
        : base(id)
    {
        IdentityUserId = identityUserId;
        SetCompanyName(companyName);
        SetCommercialRegistrationNumber(commercialRegistrationNumber);
        SetVatNumber(vatNumber);
        CompanyType = companyType;
        SetIndustry(industry);
        SetAddress(address);
        SetCity(city);
        SetContactPerson(contactPersonName, contactPersonTitle, contactPersonPhone);
        VerificationStatus = CompanyVerificationStatus.PendingVerification;
        IsActive = true;
    }

    /// <summary>
    /// Updates the company name with validation.
    /// </summary>
    public void SetCompanyName(string companyName)
    {
        CompanyName = Check.NotNullOrWhiteSpace(
            companyName,
            nameof(companyName),
            maxLength: CompanyConsts.MaxCompanyNameLength);
    }

    /// <summary>
    /// Updates the commercial registration number.
    /// </summary>
    public void SetCommercialRegistrationNumber(string crNumber)
    {
        CommercialRegistrationNumber = Check.NotNullOrWhiteSpace(
            crNumber,
            nameof(crNumber),
            maxLength: CompanyConsts.CommercialRegistrationLength);
    }

    /// <summary>
    /// Updates the VAT number.
    /// </summary>
    public void SetVatNumber(string vatNumber)
    {
        VatNumber = Check.NotNullOrWhiteSpace(
            vatNumber,
            nameof(vatNumber),
            maxLength: CompanyConsts.VatNumberLength);
    }

    /// <summary>
    /// Updates the industry.
    /// </summary>
    public void SetIndustry(string industry)
    {
        Industry = Check.NotNullOrWhiteSpace(
            industry,
            nameof(industry),
            maxLength: CompanyConsts.MaxIndustryLength);
    }

    /// <summary>
    /// Updates the address.
    /// </summary>
    public void SetAddress(string address)
    {
        Address = Check.NotNullOrWhiteSpace(
            address,
            nameof(address),
            maxLength: CompanyConsts.MaxAddressLength);
    }

    /// <summary>
    /// Updates the city.
    /// </summary>
    public void SetCity(string city)
    {
        City = Check.NotNullOrWhiteSpace(
            city,
            nameof(city),
            maxLength: CompanyConsts.MaxCityLength);
    }

    /// <summary>
    /// Updates the contact person information.
    /// </summary>
    public void SetContactPerson(string name, string title, string phone)
    {
        ContactPersonName = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: CompanyConsts.MaxContactPersonNameLength);

        ContactPersonTitle = Check.NotNullOrWhiteSpace(
            title,
            nameof(title),
            maxLength: CompanyConsts.MaxContactPersonTitleLength);

        ContactPersonPhone = Check.NotNullOrWhiteSpace(
            phone,
            nameof(phone),
            maxLength: CompanyConsts.MaxPhoneLength);
    }

    /// <summary>
    /// Updates the verification status.
    /// </summary>
    public void SetVerificationStatus(CompanyVerificationStatus status)
    {
        VerificationStatus = status;
    }

    /// <summary>
    /// Activates the company account.
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates the company account.
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }
}
