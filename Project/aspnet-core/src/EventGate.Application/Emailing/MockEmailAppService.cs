using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventGate.Emailing.Dtos;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Services;

namespace EventGate.Emailing;

/// <summary>
/// Application service for viewing mock emails in development/testing.
/// </summary>
[AllowAnonymous] // Allow access in development for easy testing
public class MockEmailAppService : ApplicationService, IMockEmailAppService
{
    private readonly MockEmailStore _mockEmailStore;

    public MockEmailAppService(MockEmailStore mockEmailStore)
    {
        _mockEmailStore = mockEmailStore;
    }

    public async Task<List<MockEmailDto>> GetAllEmailsAsync()
    {
        var emails = await _mockEmailStore.GetAllEmailsAsync();
        return emails.Select(MapToDto).ToList();
    }

    public async Task<MockEmailDto> GetEmailByIdAsync(Guid id)
    {
        var email = await _mockEmailStore.GetEmailByIdAsync(id);
        return email != null ? MapToDto(email) : null;
    }

    public async Task<int> GetEmailCountAsync()
    {
        return await _mockEmailStore.GetEmailCountAsync();
    }

    public async Task ClearAllEmailsAsync()
    {
        await _mockEmailStore.ClearAllEmailsAsync();
    }

    private static MockEmailDto MapToDto(MockEmailMessage email)
    {
        return new MockEmailDto
        {
            Id = email.Id,
            From = email.From,
            To = email.To,
            Subject = email.Subject,
            Body = email.Body,
            IsBodyHtml = email.IsBodyHtml,
            SentAt = email.SentAt
        };
    }
}
