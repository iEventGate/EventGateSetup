namespace EventGate;

public static class EventGateConsts
{
    public const string DbTablePrefix = "App";

    public const string DbSchema = null;

    /// <summary>
    /// Maximum number of verification emails that can be sent within 24 hours.
    /// </summary>
    public const int MaxVerificationEmailsPer24Hours = 3;

    /// <summary>
    /// Hours before email verification token expires.
    /// </summary>
    public const int VerificationTokenExpiryHours = 24;

    /// <summary>
    /// Days before unverified accounts are flagged for deletion.
    /// </summary>
    public const int UnverifiedAccountDeletionDays = 7;

    /// <summary>
    /// Maximum registration attempts per IP address within the rate limit window.
    /// </summary>
    public const int RegistrationRateLimit = 5;

    /// <summary>
    /// Rate limit window duration in minutes.
    /// </summary>
    public const int RateLimitWindowMinutes = 60;
}
