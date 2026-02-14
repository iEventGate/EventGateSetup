using System.Threading.Tasks;
using EventGate.Companies.Dtos;
using Volo.Abp.Application.Services;

namespace EventGate.Companies;

/// <summary>
/// Application service for company account registration and verification.
/// </summary>
public interface ICompanyAccountAppService : IApplicationService
{
    /// <summary>
    /// Registers a new company account.
    /// </summary>
    /// <param name="input">Registration data.</param>
    /// <returns>Created company information.</returns>
    Task<CompanyDto> RegisterAsync(RegisterCompanyDto input);

    /// <summary>
    /// Verifies a company email address using token.
    /// </summary>
    /// <param name="input">Verification token and user ID.</param>
    Task VerifyEmailAsync(VerifyEmailDto input);

    /// <summary>
    /// Resends verification email to a registered address.
    /// </summary>
    /// <param name="input">Email address to resend to.</param>
    Task ResendVerificationEmailAsync(ResendVerificationEmailDto input);

    /// <summary>
    /// Validates a commercial registration number with MOC API.
    /// </summary>
    /// <param name="crNumber">The CR number to validate.</param>
    /// <returns>Validation result.</returns>
    Task<CrValidationResultDto> ValidateCommercialRegistrationAsync(string crNumber);

    /// <summary>
    /// Validates a VAT registration number with ZATCA API.
    /// </summary>
    /// <param name="vatNumber">The VAT number to validate.</param>
    /// <returns>Validation result.</returns>
    Task<VatValidationResultDto> ValidateVatNumberAsync(string vatNumber);
}
