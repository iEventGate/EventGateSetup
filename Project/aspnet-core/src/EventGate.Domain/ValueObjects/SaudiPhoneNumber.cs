using System;
using System.Text.RegularExpressions;
using Volo.Abp;
using Volo.Abp.Domain.Values;

namespace EventGate.ValueObjects;

/// <summary>
/// Value object representing a Saudi phone number.
/// Must be in format +966XXXXXXXXX (13 characters total).
/// </summary>
public class SaudiPhoneNumber : ValueObject
{
    /// <summary>
    /// The phone number in international format.
    /// </summary>
    public string Value { get; private set; }

    /// <summary>
    /// Regular expression pattern for validating Saudi phone format.
    /// Format: +966 followed by 9 digits (5XXXXXXXX for mobile, 1XXXXXXXX for landline, etc.)
    /// </summary>
    public static readonly string Pattern = @"^\+966[1-9]\d{8}$";

    /// <summary>
    /// Private parameterless constructor for ORM.
    /// </summary>
    private SaudiPhoneNumber()
    {
    }

    /// <summary>
    /// Creates a new SaudiPhoneNumber value object.
    /// </summary>
    /// <param name="value">The phone number to validate and store.</param>
    /// <exception cref="ArgumentException">Thrown when the phone format is invalid.</exception>
    public SaudiPhoneNumber(string value)
    {
        Value = Validate(value);
    }

    /// <summary>
    /// Validates the phone number format.
    /// </summary>
    /// <param name="value">The phone number to validate.</param>
    /// <returns>The validated phone number.</returns>
    /// <exception cref="ArgumentException">Thrown when the phone format is invalid.</exception>
    private static string Validate(string value)
    {
        Check.NotNullOrWhiteSpace(value, nameof(value));

        if (!Regex.IsMatch(value, Pattern))
        {
            throw new ArgumentException(
                $"Phone number must be in Saudi format: +966XXXXXXXXX. Provided: {value}",
                nameof(value));
        }

        return value;
    }

    /// <summary>
    /// Checks if a string is a valid Saudi phone number format.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns>True if valid phone format, false otherwise.</returns>
    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return Regex.IsMatch(value, Pattern);
    }

    /// <summary>
    /// Normalizes a phone number by adding +966 prefix if missing.
    /// </summary>
    /// <param name="value">The phone number to normalize.</param>
    /// <returns>Normalized phone number with +966 prefix.</returns>
    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        // Remove spaces and dashes
        value = value.Replace(" ", "").Replace("-", "");

        // If starts with 966 without +, add the +
        if (value.StartsWith("966") && !value.StartsWith("+"))
        {
            return "+" + value;
        }

        // If starts with 05, replace with +9665
        if (value.StartsWith("05"))
        {
            return "+966" + value.Substring(1);
        }

        // If starts with 5 (mobile without 0), add +966
        if (value.Length == 9 && value.StartsWith("5"))
        {
            return "+966" + value;
        }

        return value;
    }

    /// <summary>
    /// Implicit conversion from SaudiPhoneNumber to string.
    /// </summary>
    public static implicit operator string(SaudiPhoneNumber phone)
    {
        return phone?.Value;
    }

    /// <summary>
    /// Explicit conversion from string to SaudiPhoneNumber.
    /// </summary>
    public static explicit operator SaudiPhoneNumber(string value)
    {
        return new SaudiPhoneNumber(value);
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
