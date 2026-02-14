using System;
using System.Threading.Tasks;
using EventGate.ExternalServices;
using EventGate.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EventGate.EntityFrameworkCore.ExternalServices;

/// <summary>
/// Mock implementation of commercial registration validator.
/// Returns success for valid CR formats. Replace with real MOC API integration.
/// </summary>
public class MockCommercialRegistrationValidator : ICommercialRegistrationValidator
{
    private readonly ILogger<MockCommercialRegistrationValidator> _logger;

    public MockCommercialRegistrationValidator(ILogger<MockCommercialRegistrationValidator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validates a CR number format and returns mock success response.
    /// </summary>
    public async Task<CrValidationResult> ValidateAsync(string crNumber)
    {
        _logger.LogInformation("Mock CR validation for: {CrNumber}", crNumber);

        await Task.Delay(100); // Simulate API call delay

        // Validate format first
        if (!CommercialRegistration.IsValid(crNumber))
        {
            return new CrValidationResult
            {
                IsValid = false,
                ErrorMessage = "Invalid CR number format. Must be 10 digits.",
                Details = "Mock validation: Format check failed"
            };
        }

        // Simulate some known test CRs that fail
        if (crNumber == "0000000000")
        {
            return new CrValidationResult
            {
                IsValid = false,
                ErrorMessage = "Commercial registration not found in MOC database.",
                Details = "Mock validation: Test invalid CR"
            };
        }

        if (crNumber == "9999999999")
        {
            return new CrValidationResult
            {
                IsValid = false,
                ErrorMessage = "Commercial registration is suspended or inactive.",
                Details = "Mock validation: Test suspended CR"
            };
        }

        // Return success for all other valid format CRs
        return new CrValidationResult
        {
            IsValid = true,
            CompanyName = $"Mock Company {crNumber}",
            Details = $"Mock validation successful at {DateTime.UtcNow:O}"
        };
    }
}
