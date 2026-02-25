using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlphaEssence.Web.Services;

public class ApiAuditService : IAuditService
{
    private readonly IApiClient _apiClient;

    public ApiAuditService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task AddAsync(LogAuditoria entry)
    {
        var request = new CriarLogAuditoriaRequest
        {
            Action = entry.Action,
            Resource = entry.Resource,
            Details = entry.Details
        };
        await _apiClient.CreateLogAsync(request);
    }

    public Task ClearAsync()
    {
        // Not implemented in API yet
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<LogAuditoria>> GetAllAsync()
    {
        var logs = await _apiClient.GetLogsAsync();
        return logs.Select(l => new LogAuditoria
        {
            Id = l.Id,
            Timestamp = l.Timestamp,
            UserName = l.UserName ?? "Sistema",
            Role = l.Role ?? "N/A",
            Action = l.Action,
            Resource = l.Resource,
            Details = l.Details
        }).ToList();
    }
}
