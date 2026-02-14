using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace EventGate.Emailing;

/// <summary>
/// Mock email store that keeps emails in memory for development/testing.
/// </summary>
public class MockEmailStore : ISingletonDependency
{
    private readonly ConcurrentBag<MockEmailMessage> _emails = new();
    private const int MaxEmails = 1000; // Keep last 1000 emails

    public Task AddEmailAsync(MockEmailMessage email)
    {
        _emails.Add(email);
        
        // Clean up old emails if we exceed the limit
        if (_emails.Count > MaxEmails)
        {
            var oldEmails = _emails.OrderBy(e => e.SentAt).Take(_emails.Count - MaxEmails).ToList();
            foreach (var oldEmail in oldEmails)
            {
                _emails.TryTake(out _);
            }
        }
        
        return Task.CompletedTask;
    }

    public Task<List<MockEmailMessage>> GetAllEmailsAsync()
    {
        return Task.FromResult(_emails.OrderByDescending(e => e.SentAt).ToList());
    }

    public Task<MockEmailMessage> GetEmailByIdAsync(Guid id)
    {
        return Task.FromResult(_emails.FirstOrDefault(e => e.Id == id));
    }

    public Task ClearAllEmailsAsync()
    {
        _emails.Clear();
        return Task.CompletedTask;
    }

    public Task<int> GetEmailCountAsync()
    {
        return Task.FromResult(_emails.Count);
    }
}
