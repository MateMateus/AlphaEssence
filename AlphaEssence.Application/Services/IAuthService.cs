using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AlphaEssence.Application.Interfaces
{
    public class AuthResult
    {
        public bool Succeeded { get; set; }
        public IEnumerable<string> Errors { get; set; } = new List<string>();
    }

    public interface IAuthService
    {
        Task<bool> LoginAsync(string email, string password, bool rememberMe);
        Task LogoutAsync();
        string? GetUserId(ClaimsPrincipal user);
        Task<AuthResult> RegisterAndLoginAsync(string email, string password, string nomeCompleto);
    }
}
