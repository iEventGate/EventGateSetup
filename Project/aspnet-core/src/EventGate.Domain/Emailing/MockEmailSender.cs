using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;

namespace EventGate.Emailing;

/// <summary>
/// Mock email sender for development that stores emails in memory instead of sending.
/// </summary>
[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IEmailSender))]
public class MockEmailSender : IEmailSender, ITransientDependency
{
    private readonly MockEmailStore _mockEmailStore;
    private readonly ILogger<MockEmailSender> _logger;

    public MockEmailSender(
        MockEmailStore mockEmailStore,
        ILogger<MockEmailSender> logger)
    {
        _mockEmailStore = mockEmailStore;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string body, bool isBodyHtml = true, AdditionalEmailSendingArgs args = null)
    {
        var email = new MockEmailMessage
        {
            To = to,
            Subject = subject,
            Body = body,
            IsBodyHtml = isBodyHtml
        };

        await _mockEmailStore.AddEmailAsync(email);

        _logger.LogInformation(
            "Mock Email Sent: To={To}, Subject={Subject}, ID={EmailId}",
            to,
            subject,
            email.Id);
    }

    public async Task SendAsync(string from, string to, string subject, string body, bool isBodyHtml = true, AdditionalEmailSendingArgs args = null)
    {
        var email = new MockEmailMessage
        {
            From = from,
            To = to,
            Subject = subject,
            Body = body,
            IsBodyHtml = isBodyHtml
        };

        await _mockEmailStore.AddEmailAsync(email);

        _logger.LogInformation(
            "Mock Email Sent: From={From}, To={To}, Subject={Subject}, ID={EmailId}",
            from,
            to,
            subject,
            email.Id);
    }

    public Task SendAsync(MailMessage mail, bool normalize = true)
    {
        var email = new MockEmailMessage
        {
            From = mail.From?.Address ?? "noreply@eventgate.sa",
            To = string.Join("; ", mail.To),
            Subject = mail.Subject,
            Body = mail.Body,
            IsBodyHtml = mail.IsBodyHtml
        };

        _mockEmailStore.AddEmailAsync(email);

        _logger.LogInformation(
            "Mock Email Sent: To={To}, Subject={Subject}, ID={EmailId}",
            email.To,
            mail.Subject,
            email.Id);

        return Task.CompletedTask;
    }

    public async Task QueueAsync(string to, string subject, string body, bool isBodyHtml = true, AdditionalEmailSendingArgs args = null)
    {
        // For mock, we just send immediately
        await SendAsync(to, subject, body, isBodyHtml, args);
    }

    public async Task QueueAsync(string from, string to, string subject, string body, bool isBodyHtml = true, AdditionalEmailSendingArgs args = null)
    {
        // For mock, we just send immediately
        await SendAsync(from, to, subject, body, isBodyHtml, args);
    }
}
