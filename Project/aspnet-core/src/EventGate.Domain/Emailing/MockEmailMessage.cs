using System;

namespace EventGate.Emailing;

/// <summary>
/// Represents a mock email message stored in memory for development/testing.
/// </summary>
public class MockEmailMessage
{
    public Guid Id { get; set; }
    public string To { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public bool IsBodyHtml { get; set; }
    public DateTime SentAt { get; set; }
    public string From { get; set; }
    
    public MockEmailMessage()
    {
        Id = Guid.NewGuid();
        SentAt = DateTime.UtcNow;
        From = "noreply@eventgate.sa";
    }
}
