namespace EventGate.Enums;

/// <summary>
/// Represents the type of company entity registering on the platform.
/// </summary>
public enum CompanyType
{
    /// <summary>
    /// Government entity (requires @gov.sa email domain).
    /// </summary>
    Government = 1,

    /// <summary>
    /// Semi-government entity (requires additional documentation).
    /// </summary>
    SemiGovernment = 2,

    /// <summary>
    /// Private sector company.
    /// </summary>
    Private = 3
}
