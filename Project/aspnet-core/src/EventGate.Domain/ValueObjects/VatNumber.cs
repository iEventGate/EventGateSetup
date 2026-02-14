using System;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace EventGate.ValueObjects;

/// <summary>
/// Value object representing a Saudi VAT registration number.
/// Must be exactly 15 digits.
/// </summary>
public class VatNumber : ValueObject
{
    /// <summary>
    /// The 15-digit VAT registration number.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Regular expression pattern for validating VAT format (15 digits).
    /// </summary>
    public static readonly string Pattern = @"^\d{15}$";

    /// <summary>
    /// Private parameterless constructor for ORM.
    /// </summary>
    private VatNumber()
    {
    }

    /// <summary>
    /// Creates a new VatNumber value object.
    /// </summary>
    /// <param name="value">The VAT number to validate and store.</param>
    /// <exception cref="ArgumentException">Thrown when the VAT format is invalid.</exception>
    public VatNumber(string value)
    {
        Value = Validate(value);
    }

    /// <summary>
    /// Validates the VAT number format.
    /// </summary>
    /// <param name="value">The VAT number to validate.</param>
    /// <returns>The validated VAT number.</returns>
    /// <exception cref="ArgumentException">Thrown when the VAT format is invalid.</exception>
    private static string Validate(string value)
    {
        Check.NotNullOrWhiteSpace(value, nameof(value));

        if (!Regex.IsMatch(value, Pattern))
        {
            throw new ArgumentException(
                $"VAT number must be exactly 15 digits. Provided: {value}",
                nameof(value));
        }

        return value;
    }

    /// <summary>
    /// Checks if a string is a valid VAT number format.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns>True if valid VAT format, false otherwise.</returns>
    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Regex.IsMatch(value, Pattern);
    }

    /// <summary>
    /// Implicit conversion from VatNumber to string.
    /// </summary>
    public static implicit operator string(VatNumber vat)
    {
        return vat?.Value;
    }

    /// <summary>
    /// Explicit conversion from string to VatNumber.
    /// </summary>
    public static explicit operator VatNumber(string value)
    {
        return new VatNumber(value);
    }

    /// <summary>
    /// Returns the components used for equality comparison.
    /// </summary>
    protected override System.Collections.Generic.IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
