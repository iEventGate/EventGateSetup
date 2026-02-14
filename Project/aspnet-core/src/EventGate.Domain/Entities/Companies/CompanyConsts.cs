namespace EventGate.Entities.Companies;

/// <summary>
/// Constants for Company entity validation and constraints.
/// </summary>
public static class CompanyConsts
{
    /// <summary>
    /// Maximum length for company name.
    /// </summary>
    public const int MaxCompanyNameLength = 200;

    /// <summary>
    /// Length of commercial registration number (10 digits).
    /// </summary>
    public const int CommercialRegistrationLength = 10;

    /// <summary>
    /// Length of VAT number (15 digits).
    /// </summary>
    public const int VatNumberLength = 15;

    /// <summary>
    /// Maximum length for industry field.
    /// </summary>
    public const int MaxIndustryLength = 100;

    /// <summary>
    /// Maximum length for address field.
    /// </summary>
    public const int MaxAddressLength = 500;

    /// <summary>
    /// Maximum length for city field.
    /// </summary>
    public const int MaxCityLength = 100;

    /// <summary>
    /// Maximum length for contact person name.
    /// </summary>
    public const int MaxContactPersonNameLength = 100;

    /// <summary>
    /// Maximum length for contact person title.
    /// </summary>
    public const int MaxContactPersonTitleLength = 100;

    /// <summary>
    /// Maximum length for phone number (+966XXXXXXXXX).
    /// </summary>
    public const int MaxPhoneLength = 15;

    /// <summary>
    /// Minimum length for phone number.
    /// </summary>
    public const int MinPhoneLength = 13;
}
