using System;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace EventGate.ValueObjects;

/// <summary>
/// Value object representing a Saudi Commercial Registration number.
/// Must be exactly 10 digits.
/// </summary>
public class CommercialRegistration : ValueObject
{
    /// <summary>
    /// The 10-digit commercial registration number.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Regular expression pattern for validating CR format (10 digits).
    /// </summary>
    public static readonly string Pattern = @"^\d{10}$";

    /// <summary>
    /// Private parameterless constructor for ORM.
    /// </summary>
    private CommercialRegistration()
    {
    }

    /// <summary>
    /// Creates a new CommercialRegistration value object.
    /// </summary>
    /// <param name="value">The CR number to validate and store.</param>
    /// <exception cref="ArgumentException">Thrown when the CR format is invalid.</exception>
    public CommercialRegistration(string value)
    {
        Value = Validate(value);
    }

    /// <summary>
    /// Validates the commercial registration number format.
    /// </summary>
    /// <param name="value">The CR number to validate.</param>
    /// <returns>The validated CR number.</returns>
    /// <exception cref="ArgumentException">Thrown when the CR format is invalid.</exception>
    private static string Validate(string value)
    {
        Check.NotNullOrWhiteSpace(value, nameof(value));

        if (!Regex.IsMatch(value, Pattern))
        {
            throw new ArgumentException(
                $"Commercial Registration number must be exactly 10 digits. Provided: {value}",
                nameof(value));
        }

        return value;
    }

    /// <summary>
    /// Checks if a string is a valid CR number format.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns>True if valid CR format, false otherwise.</returns>
    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Regex.IsMatch(value, Pattern);
    }

    /// <summary>
    /// Implicit conversion from string to CommercialRegistration.
    /// </summary>
    public static implicit operator string(CommercialRegistration cr)
    {
        return cr?.Value;
    }

    /// <summary>
    /// Explicit conversion from string to CommercialRegistration.
    /// </summary>
    public static explicit operator CommercialRegistration(string value)
    {
        return new CommercialRegistration(value);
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
