using System;
using System.Collections.Generic;

namespace AlphaEssence.Application.Dtos;

public class LogAuditoriaDto
{
    public long Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string? UserName { get; set; }
    public string? Role { get; set; }
    public string? Action { get; set; }
    public string? Resource { get; set; }
    public string? Details { get; set; }
}

public class CriarLogAuditoriaRequest
{
    public string? Action { get; set; }
    public string? Resource { get; set; }
    public string? Details { get; set; }
}

public class PermissaoCargoDto
{
    public string Key { get; set; } = string.Empty;
    public List<string> CanViewRoles { get; set; } = new();
    public List<string> CanEditRoles { get; set; } = new();
}

public class UpdatePermissaoRequest
{
    public List<string> CanViewRoles { get; set; } = new();
    public List<string> CanEditRoles { get; set; } = new();
}
