using System;

namespace AlphaEssence.Domain.Entities
{
    public class ConfiguracaoSistema
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string? Value { get; set; }
    }
}
