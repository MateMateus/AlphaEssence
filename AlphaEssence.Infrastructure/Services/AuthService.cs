using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using AlphaEssence.Infrastructure.Entities;
using AlphaEssence.Application.Interfaces;

namespace AlphaEssence.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;

        public AuthService(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<bool> LoginAsync(string email, string password, bool rememberMe)
        {
            var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, false);
            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public string? GetUserId(ClaimsPrincipal user)
        {
            return _userManager.GetUserId(user);
        }

        public async Task<AuthResult> RegisterAndLoginAsync(string email, string password, string nomeCompleto)
        {
            var novo = new AppUser
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                Nome = nomeCompleto
            };

            var result = await _userManager.CreateAsync(novo, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(novo, "Usuario");
                await _signInManager.SignInAsync(novo, isPersistent: false);
                return new AuthResult { Succeeded = true };
            }

            return new AuthResult 
            { 
                Succeeded = false, 
                Errors = result.Errors.Select(e => e.Description) 
            };
        }
    }
}
