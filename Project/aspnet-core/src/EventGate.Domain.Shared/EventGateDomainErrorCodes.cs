namespace EventGate;

public static class EventGateDomainErrorCodes
{
    /* You can add your business exception error codes here, as constants */

    /// <summary>
    /// Error code for duplicate email address during registration.
    /// </summary>
    public const string DuplicateEmail = "EventGate:DuplicateEmail";

    /// <summary>
    /// Error code for duplicate commercial registration number.
    /// </summary>
    public const string DuplicateCommercialRegistration = "EventGate:DuplicateCommercialRegistration";

    /// <summary>
    /// Error code for invalid commercial registration number (failed MOC validation).
    /// </summary>
    public const string InvalidCommercialRegistration = "EventGate:InvalidCommercialRegistration";

    /// <summary>
    /// Error code for invalid VAT number (failed ZATCA validation).
    /// </summary>
    public const string InvalidVatNumber = "EventGate:InvalidVatNumber";

    /// <summary>
    /// Error code for expired email verification token.
    /// </summary>
    public const string ExpiredVerificationToken = "EventGate:ExpiredVerificationToken";

    /// <summary>
    /// Error code for exceeding maximum verification email attempts.
    /// </summary>
    public const string MaxVerificationAttemptsExceeded = "EventGate:MaxVerificationAttemptsExceeded";

    /// <summary>
    /// Error code for invalid government email domain.
    /// </summary>
    public const string InvalidGovernmentEmail = "EventGate:InvalidGovernmentEmail";

    /// <summary>
    /// Error code for exceeding registration rate limit.
    /// </summary>
    public const string RegistrationRateLimitExceeded = "EventGate:RegistrationRateLimitExceeded";
}
