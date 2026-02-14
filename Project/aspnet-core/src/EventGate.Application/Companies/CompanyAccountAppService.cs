using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using EventGate.Companies.Dtos;
using EventGate.Entities.Companies;
using EventGate.Enums;
using EventGate.ExternalServices;
using EventGate.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.TextTemplating;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace EventGate.Companies;

/// <summary>
/// Application service for company account registration and verification.
/// </summary>
public class CompanyAccountAppService : EventGateAppService, ICompanyAccountAppService
{
    private readonly CompanyManager _companyManager;
    private readonly IRepository<Company, Guid> _companyRepository;
    private readonly IdentityUserManager _userManager;
    private readonly IIdentityUserRepository _userRepository;
    private readonly IEmailSender _emailSender;
    private readonly ICommercialRegistrationValidator _crValidator;
    private readonly IVatNumberValidator _vatValidator;
    private readonly IDistributedCache<string> _cache;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CompanyAccountAppService> _logger;

    private static readonly string[] GovernmentEmailDomains = new[]
    {
        "@gov.sa",
        "@moh.gov.sa",
        "@mof.gov.sa",
        "@moe.gov.sa",
        "@moi.gov.sa",
        "@spa.gov.sa"
    };

    public CompanyAccountAppService(
        CompanyManager companyManager,
        IRepository<Company, Guid> companyRepository,
        IdentityUserManager userManager,
        IIdentityUserRepository userRepository,
        IEmailSender emailSender,
        ICommercialRegistrationValidator crValidator,
        IVatNumberValidator vatValidator,
        IDistributedCache<string> cache,
        IConfiguration configuration,
        ILogger<CompanyAccountAppService> logger)
    {
        _companyManager = companyManager;
        _companyRepository = companyRepository;
        _userManager = userManager;
        _userRepository = userRepository;
        _emailSender = emailSender;
        _crValidator = crValidator;
        _vatValidator = vatValidator;
        _cache = cache;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new company account with email verification.
    /// </summary>
    [AllowAnonymous]
    public async Task<CompanyDto> RegisterAsync(RegisterCompanyDto input)
    {
        _logger.LogInformation("Starting company registration for email: {Email}", input.Email);

        // Check rate limiting
        await CheckRateLimitAsync();

        // Validate government email domain if needed
        // Disabled: Allow any email domain for all company types
        // if (input.CompanyType == CompanyType.Government)
        // {
        //     ValidateGovernmentEmail(input.Email);
        // }

        // Validate email uniqueness
        await _companyManager.ValidateUniqueEmailAsync(input.Email);

        // Normalize phone numbers
        var normalizedPhone = SaudiPhoneNumber.Normalize(input.Phone);
        var normalizedContactPhone = SaudiPhoneNumber.Normalize(input.ContactPersonPhone);

        // Create Identity User
        var user = new IdentityUser(
            GuidGenerator.Create(),
            userName: input.Email, // Use email as username
            email: input.Email,
            tenantId: CurrentTenant.Id);

        var identityResult = await _userManager.CreateAsync(user, input.Password);
        if (!identityResult.Succeeded)
        {
            throw new UserFriendlyException(
                string.Join(", ", identityResult.Errors.Select(e => e.Description)));
        }

        try
        {
            // Create Company entity using CompanyManager (handles CR/VAT validation)
            var company = await _companyManager.CreateAsync(
                identityUserId: user.Id,
                companyName: input.CompanyName,
                commercialRegistrationNumber: input.CommercialRegistrationNumber,
                vatNumber: input.VatNumber,
                companyType: input.CompanyType,
                industry: input.Industry,
                address: input.Address,
                city: input.City,
                contactPersonName: input.ContactPersonName,
                contactPersonTitle: input.ContactPersonTitle,
                contactPersonPhone: normalizedContactPhone);

            // Send verification email
            await SendVerificationEmailAsync(user);

            _logger.LogInformation(
                "Company registration successful. CompanyId: {CompanyId}, UserId: {UserId}",
                company.Id,
                user.Id);

            return company.MapToDto();
        }
        catch (Exception)
        {
            // If company creation fails, delete the user account
            await _userManager.DeleteAsync(user);
            throw;
        }
    }

    /// <summary>
    /// Verifies email using token.
    /// </summary>
    [AllowAnonymous]
    public async Task VerifyEmailAsync(VerifyEmailDto input)
    {
        _logger.LogInformation("Email verification attempt for user: {UserId}", input.UserId);

        var user = await _userManager.FindByIdAsync(input.UserId);
        if (user == null)
        {
            throw new UserFriendlyException("Invalid verification link.");
        }

        // Verify the token
        var result = await _userManager.ConfirmEmailAsync(user, input.Token);
        if (!result.Succeeded)
        {
            throw new BusinessException(EventGateDomainErrorCodes.ExpiredVerificationToken)
                .WithData("UserId", input.UserId);
        }

        // Update company verification status
        var company = await _companyManager.FindByIdentityUserIdAsync(user.Id);
        if (company != null)
        {
            await _companyManager.UpdateVerificationStatusAsync(
                company.Id,
                CompanyVerificationStatus.EmailVerified);
        }

        _logger.LogInformation("Email verification successful for user: {UserId}", input.UserId);
    }

    /// <summary>
    /// Resends verification email with rate limiting.
    /// </summary>
    public async Task ResendVerificationEmailAsync(ResendVerificationEmailDto input)
    {
        _logger.LogInformation("Resend verification email request for: {Email}", input.Email);

        var user = await _userManager.FindByEmailAsync(input.Email);
        if (user == null)
        {
            throw new UserFriendlyException("Email address not found.");
        }

        if (user.EmailConfirmed)
        {
            throw new UserFriendlyException("Email is already verified.");
        }

        // Check resend rate limit (max 3 per 24 hours)
        await CheckResendRateLimitAsync(user.Id);

        // Generate new token and send email
        await SendVerificationEmailAsync(user);

        _logger.LogInformation("Verification email resent to: {Email}", input.Email);
    }

    /// <summary>
    /// Validates CR number with external service.
    /// </summary>
    [AllowAnonymous]
    public async Task<CrValidationResultDto> ValidateCommercialRegistrationAsync(string crNumber)
    {
        _logger.LogInformation("CR validation request for: {CrNumber}", crNumber);

        // Validate format first
        if (!CommercialRegistration.IsValid(crNumber))
        {
            return new CrValidationResultDto
            {
                IsValid = false,
                ErrorMessage = "Invalid CR number format. Must be 10 digits."
            };
        }

        var result = await _crValidator.ValidateAsync(crNumber);

        return new CrValidationResultDto
        {
            IsValid = result.IsValid,
            CompanyName = result.CompanyName,
            ErrorMessage = result.ErrorMessage,
            Details = result.Details
        };
    }

    /// <summary>
    /// Validates VAT number with external service.
    /// </summary>
    [AllowAnonymous]
    public async Task<VatValidationResultDto> ValidateVatNumberAsync(string vatNumber)
    {
        _logger.LogInformation("VAT validation request for: {VatNumber}", vatNumber);

        // Validate format first
        if (!VatNumber.IsValid(vatNumber))
        {
            return new VatValidationResultDto
            {
                IsValid = false,
                ErrorMessage = "Invalid VAT number format. Must be 15 digits."
            };
        }

        var result = await _vatValidator.ValidateAsync(vatNumber);

        return new VatValidationResultDto
        {
            IsValid = result.IsValid,
            CompanyName = result.CompanyName,
            ErrorMessage = result.ErrorMessage,
            Details = result.Details
        };
    }

    #region Private Helper Methods

    private void ValidateGovernmentEmail(string email)
    {
        var isGovernmentDomain = GovernmentEmailDomains.Any(domain =>
            email.EndsWith(domain, StringComparison.OrdinalIgnoreCase));

        if (!isGovernmentDomain)
        {
            throw new BusinessException(EventGateDomainErrorCodes.InvalidGovernmentEmail)
                .WithData("Email", email)
                .WithData("AllowedDomains", string.Join(", ", GovernmentEmailDomains));
        }
    }

    private async Task SendVerificationEmailAsync(IdentityUser user)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = HttpUtility.UrlEncode(token);

        var baseUrl = _configuration["App:ClientUrl"] ?? "http://localhost:4200";
        var verificationUrl = $"{baseUrl}/account/verify-email?userId={user.Id}&token={encodedToken}";

        var emailBody = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: 'Inter', Arial, sans-serif; line-height: 1.6; color: #1F2937; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2563EB; color: white; padding: 30px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background-color: #F9FAFB; padding: 30px; border-radius: 0 0 8px 8px; }}
        .button {{ display: inline-block; padding: 12px 24px; background-color: #2563EB; color: white; text-decoration: none; border-radius: 8px; margin: 20px 0; }}
        .footer {{ text-align: center; margin-top: 20px; font-size: 12px; color: #6B7280; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Welcome to EventGate</h1>
        </div>
        <div class=""content"">
            <p>Hello,</p>
            <p>Thank you for registering with EventGate. Please verify your email address by clicking the button below:</p>
            <center>
                <a href=""{verificationUrl}"" class=""button"">Verify Email Address</a>
            </center>
            <p><strong>Important:</strong> This link will expire in 24 hours.</p>
            <p>If you didn't create an account, please ignore this email.</p>
            <p>Best regards,<br>The EventGate Team</p>
        </div>
        <div class=""footer"">
            <p>© {DateTime.UtcNow.Year} EventGate. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

        await _emailSender.SendAsync(
            to: user.Email,
            subject: "Verify Your EventGate Account",
            body: emailBody,
            isBodyHtml: true);

        // Track resend attempts
        await IncrementResendCountAsync(user.Id);
    }

    private async Task CheckRateLimitAsync()
    {
        // Implementation would use IP address from HttpContext
        // For now, simplified version
        // TODO: Implement proper IP-based rate limiting
        await Task.CompletedTask;
    }

    private async Task CheckResendRateLimitAsync(Guid userId)
    {
        var cacheKey = $"ResendVerification:{userId}";
        var countStr = await _cache.GetAsync(cacheKey);

        var count = string.IsNullOrEmpty(countStr) ? 0 : int.Parse(countStr);

        if (count >= EventGateConsts.MaxVerificationEmailsPer24Hours)
        {
            throw new BusinessException(EventGateDomainErrorCodes.MaxVerificationAttemptsExceeded)
                .WithData("MaxAttempts", EventGateConsts.MaxVerificationEmailsPer24Hours);
        }
    }

    private async Task IncrementResendCountAsync(Guid userId)
    {
        var cacheKey = $"ResendVerification:{userId}";
        var countStr = await _cache.GetAsync(cacheKey);

        var count = string.IsNullOrEmpty(countStr) ? 0 : int.Parse(countStr);
        count++;

        await _cache.SetAsync(
            cacheKey,
            count.ToString(),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(EventGateConsts.VerificationTokenExpiryHours)
            });
    }

    #endregion
}
