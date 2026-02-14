using System;

namespace EventGate.Emailing.Dtos;

/// <summary>
/// DTO for mock email message.
/// </summary>
public class MockEmailDto
{
    public Guid Id { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public bool IsBodyHtml { get; set; }
    public DateTime SentAt { get; set; }
}
