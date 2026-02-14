using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EventGate.Emailing.Dtos;
using Volo.Abp.Application.Services;

namespace EventGate.Emailing;

/// <summary>
/// Application service for viewing mock emails (development/testing only).
/// </summary>
public interface IMockEmailAppService : IApplicationService
{
    Task<List<MockEmailDto>> GetAllEmailsAsync();
    Task<MockEmailDto> GetEmailByIdAsync(Guid id);
    Task<int> GetEmailCountAsync();
    Task ClearAllEmailsAsync();
}
