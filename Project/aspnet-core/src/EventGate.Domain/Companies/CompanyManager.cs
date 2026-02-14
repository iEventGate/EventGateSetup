using System;
using System.Threading.Tasks;
using EventGate.Entities.Companies;
using EventGate.Enums;
using EventGate.ExternalServices;
using EventGate.ValueObjects;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Identity;

namespace EventGate.Companies;

/// <summary>
/// Domain service for managing company entities and business rules.
/// </summary>
public class CompanyManager : DomainService
{
    private readonly IRepository<Company, Guid> _companyRepository;
    private readonly IIdentityUserRepository _userRepository;
    private readonly ICommercialRegistrationValidator _crValidator;
    private readonly IVatNumberValidator _vatValidator;
    private readonly ILogger<CompanyManager> _logger;

    public CompanyManager(
        IRepository<Company, Guid> companyRepository,
        IIdentityUserRepository userRepository,
        ICommercialRegistrationValidator crValidator,
        IVatNumberValidator vatValidator,
        ILogger<CompanyManager> logger)
    {
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _crValidator = crValidator;
        _vatValidator = vatValidator;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new company with full business rule validation.
    /// </summary>
    public async Task<Company> CreateAsync(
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
    {
        // Validate CR format using value object
        var cr = new CommercialRegistration(commercialRegistrationNumber);

        // Validate VAT format using value object
        var vat = new VatNumber(vatNumber);

        // Validate phone format using value object  
        var phone = new SaudiPhoneNumber(SaudiPhoneNumber.Normalize(contactPersonPhone));

        // Check CR uniqueness
        await ValidateUniqueCommercialRegistrationAsync(commercialRegistrationNumber);

        // Validate CR with external service
        var crValidation = await _crValidator.ValidateAsync(commercialRegistrationNumber);
        if (!crValidation.IsValid)
        {
            throw new BusinessException(EventGateDomainErrorCodes.InvalidCommercialRegistration)
                .WithData("CrNumber", commercialRegistrationNumber)
                .WithData("Details", crValidation.ErrorMessage);
        }

        _logger.LogInformation(
            "CR validation successful for {CrNumber}. Company: {CompanyName}",
            commercialRegistrationNumber,
            crValidation.CompanyName);

        // Validate VAT with external service
        var vatValidation = await _vatValidator.ValidateAsync(vatNumber);
        if (!vatValidation.IsValid)
        {
            throw new BusinessException(EventGateDomainErrorCodes.InvalidVatNumber)
                .WithData("VatNumber", vatNumber)
                .WithData("Details", vatValidation.ErrorMessage);
        }

        _logger.LogInformation(
            "VAT validation successful for {VatNumber}. Company: {CompanyName}",
            vatNumber,
            vatValidation.CompanyName);

        // Create the company entity
        var company = new Company(
            GuidGenerator.Create(),
            identityUserId,
            companyName,
            commercialRegistrationNumber,
            vatNumber,
            companyType,
            industry,
            address,
            city,
            contactPersonName,
            contactPersonTitle,
            phone.Value);

        return await _companyRepository.InsertAsync(company, autoSave: true);
    }

    /// <summary>
    /// Validates that the email is not already registered.
    /// </summary>
    public async Task ValidateUniqueEmailAsync(string email)
    {
        var existingUser = await _userRepository.FindByNormalizedEmailAsync(email.ToUpperInvariant());
        if (existingUser != null)
        {
            throw new BusinessException(EventGateDomainErrorCodes.DuplicateEmail)
                .WithData("Email", email);
        }
    }

    /// <summary>
    /// Validates that the commercial registration number is not already registered.
    /// </summary>
    public async Task ValidateUniqueCommercialRegistrationAsync(string crNumber)
    {
        var existingCompany = await _companyRepository.FirstOrDefaultAsync(
            c => c.CommercialRegistrationNumber == crNumber);

        if (existingCompany != null)
        {
            throw new BusinessException(EventGateDomainErrorCodes.DuplicateCommercialRegistration)
                .WithData("CrNumber", crNumber);
        }
    }

    /// <summary>
    /// Updates company verification status.
    /// </summary>
    public async Task UpdateVerificationStatusAsync(Guid companyId, CompanyVerificationStatus status)
    {
        var company = await _companyRepository.GetAsync(companyId);
        company.SetVerificationStatus(status);
        await _companyRepository.UpdateAsync(company, autoSave: true);
    }

    /// <summary>
    /// Finds a company by its associated Identity User ID.
    /// </summary>
    public async Task<Company> FindByIdentityUserIdAsync(Guid identityUserId)
    {
        return await _companyRepository.FirstOrDefaultAsync(c => c.IdentityUserId == identityUserId);
    }
}
