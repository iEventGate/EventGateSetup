using System;
using System.Threading.Tasks;
using EventGate.ExternalServices;
using EventGate.ValueObjects;
using Microsoft.Extensions.Logging;

namespace EventGate.EntityFrameworkCore.ExternalServices;

/// <summary>
/// Mock implementation of VAT number validator.
/// Returns success for valid VAT formats. Replace with real ZATCA API integration.
/// </summary>
public class MockVatNumberValidator : IVatNumberValidator
{
    private readonly ILogger<MockVatNumberValidator> _logger;

    public MockVatNumberValidator(ILogger<MockVatNumberValidator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validates a VAT number format and returns mock success response.
    /// </summary>
    public async Task<VatValidationResult> ValidateAsync(string vatNumber)
    {
        _logger.LogInformation("Mock VAT validation for: {VatNumber}", vatNumber);

        await Task.Delay(100); // Simulate API call delay

        // Validate format first
        if (!VatNumber.IsValid(vatNumber))
        {
            return new VatValidationResult
            {
                IsValid = false,
                ErrorMessage = "Invalid VAT number format. Must be 15 digits.",
                Details = "Mock validation: Format check failed"
            };
        }

        // Simulate some known test VAT numbers that fail
        if (vatNumber == "000000000000000")
        {
            return new VatValidationResult
            {
                IsValid = false,
                ErrorMessage = "VAT number not found in ZATCA database.",
                Details = "Mock validation: Test invalid VAT"
            };
        }

        if (vatNumber == "999999999999999")
        {
            return new VatValidationResult
            {
                IsValid = false,
                ErrorMessage = "VAT registration is suspended or inactive.",
                Details = "Mock validation: Test suspended VAT"
            };
        }

        // Return success for all other valid format VAT numbers
        return new VatValidationResult
        {
            IsValid = true,
            CompanyName = $"Mock Company VAT-{vatNumber.Substring(0, 5)}",
            Details = $"Mock validation successful at {DateTime.UtcNow:O}"
        };
    }
}
