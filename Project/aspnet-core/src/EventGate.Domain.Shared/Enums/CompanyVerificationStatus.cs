namespace EventGate.Enums;

/// <summary>
/// Represents the verification status of a company account.
/// </summary>
public enum CompanyVerificationStatus
{
    /// <summary>
    /// Account created but email not yet verified.
    /// </summary>
    PendingVerification = 1,

    /// <summary>
    /// Email address has been verified.
    /// </summary>
    EmailVerified = 2,

    /// <summary>
    /// Documents have been submitted and verified by admin.
    /// </summary>
    DocumentVerified = 3,

    /// <summary>
    /// Verification has been rejected by admin.
    /// </summary>
    Rejected = 4
}
