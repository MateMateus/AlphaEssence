using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using AlphaEssence.Web.Services;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Web.Models;
using AlphaEssence.Domain.Entities;
using System.Linq;
using System;
using System.Collections.Generic;

namespace AlphaEssence.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class UsuariosController : Controller
    {
        private readonly IApiClient _apiClient;
        private readonly IAuthService _authService;
        private readonly IOrderService _orderService;
        private readonly IPermissionService _permissionService;
        private readonly IAuditService _auditService;

        public UsuariosController(
            IApiClient apiClient,
            IAuthService authService,
            IOrderService orderService,
            IPermissionService permissionService,
            IAuditService auditService)
        {
            _apiClient = apiClient;
            _authService = authService;
            _orderService = orderService;
            _permissionService = permissionService;
            _auditService = auditService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            // O perfil agora vem das claims (nome, email) ou de uma chamada GetMe na API
            // Para simplicidade, usamos as claims atuais
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return NotFound();

            // Opcional: Buscar dados atualizados da API
            var usuarios = await _apiClient.GetUsuariosAsync();
            var user = usuarios.FirstOrDefault(u => u.Email == email);
            
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(PainelUserDto model)
        {
            // Atualização de perfil via API
            var request = new PainelUpdateUserRequest
            {
                Id = model.Id,
                Name = model.Name,
                Email = model.Email,
                Role = model.Role
            };

            var success = await _apiClient.UpdateUsuarioAsync(model.Id, request);
            if (!success)
            {
                ModelState.AddModelError("", "Erro ao atualizar perfil na API.");
                return View(model);
            }

            TempData["Ok"] = "Perfil atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Historico()
        {
            var userId = _authService.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var orders = await _orderService.GetByUserAsync(userId);
            return View(orders);
        }

        [HttpGet]
        [Authorize(Policy = "PodeVisualizarUsuario")]
        [Route("painel/usuarios")]
        public async Task<IActionResult> Contas()
        {
            var users = await _apiClient.GetUsuariosAsync();
            return View(users);
        }

        [HttpGet]
        [Authorize(Policy = "PodeCriarUsuario")]
        [Route("painel/usuarios/novo")]
        public IActionResult CriarConta()
        {
            return View(new RegisterVm());
        }

        [HttpPost]
        [Authorize(Policy = "PodeCriarUsuario")]
        [Route("painel/usuarios/novo")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarConta(RegisterVm model)
        {
            if (!ModelState.IsValid) return View(model);

            var request = new PainelCreateUserRequest
            {
                Email = model.Email,
                Name = model.Nome + " " + model.Sobrenome,
                Password = model.Password,
                Role = "Usuario" // Default
            };

            var user = await _apiClient.CreateUsuarioAsync(request);
            if (user != null)
            {
                await _auditService.AddAsync(new LogAuditoria
                {
                    UserName = User.Identity?.Name,
                    Role = "Administrador",
                    Action = "create_user",
                    Resource = "User",
                    Details = model.Email
                });
                return RedirectToAction(nameof(Contas));
            }

            ModelState.AddModelError("", "Erro ao criar usuário via API.");
            return View(model);
        }

        [HttpGet]
        [Authorize(Policy = "PodeEditarUsuario")]
        [Route("painel/usuarios/editar/{id}")]
        public async Task<IActionResult> EditarConta(string id)
        {
            var user = await _apiClient.GetUsuarioByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [Authorize(Policy = "PodeEditarUsuario")]
        [Route("painel/usuarios/editar/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarConta(PainelUserDto model)
        {
            var request = new PainelUpdateUserRequest
            {
                Id = model.Id,
                Name = model.Name,
                Email = model.Email,
                Role = model.Role
            };

            var success = await _apiClient.UpdateUsuarioAsync(model.Id, request);
            if (success)
            {
                await _auditService.AddAsync(new LogAuditoria
                {
                    UserName = User.Identity?.Name,
                    Role = "Administrador",
                    Action = "update_user",
                    Resource = "User",
                    Details = model.Email
                });
                return RedirectToAction(nameof(Contas));
            }

            ModelState.AddModelError("", "Erro ao atualizar usuário via API.");
            return View(model);
        }

        [HttpPost]
        [Authorize(Policy = "PodeExcluirUsuario")]
        [Route("painel/usuarios/remover/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverConta(string id)
        {
            var success = await _apiClient.DeleteUsuarioAsync(id);
            if (success)
            {
                await _auditService.AddAsync(new LogAuditoria
                {
                    UserName = User.Identity?.Name,
                    Role = "Administrador",
                    Action = "delete_user",
                    Resource = "User",
                    Details = id
                });
                TempData["Ok"] = "Usuário removido com sucesso (Soft-delete).";
            }
            else
            {
                TempData["Error"] = "Erro ao remover usuário via API.";
            }

            return RedirectToAction(nameof(Contas));
        }

        [HttpGet]
        [Authorize(Policy = "PodeGerenciarPermissoes")]
        [Route("painel/permissoes")]
        public async Task<IActionResult> Permissoes()
        {
            var list = await _permissionService.GetAllAsync();
            return View(list);
        }

        [HttpGet]
        [Authorize(Policy = "PodeGerenciarPermissoes")]
        [Route("painel/permissoes/editar")]
        public async Task<IActionResult> EditarPermissao(string key)
        {
            var s = await _permissionService.GetByKeyAsync(key);
            if (s == null) return NotFound();
            return View(s);
        }

        [HttpPost]
        [Authorize(Policy = "PodeGerenciarPermissoes")]
        [Route("painel/permissoes/editar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPermissao(string key, string[] canViewRoles, string[] canEditRoles)
        {
            var ok = await _permissionService.UpdateRolesAsync(key, canViewRoles ?? Array.Empty<string>(), canEditRoles ?? Array.Empty<string>());
            if (!ok) return NotFound();

            await _auditService.AddAsync(new LogAuditoria
            {
                UserName = User.Identity?.Name,
                Role = "Administrador",
                Action = "update_permission",
                Resource = key,
                Details = $"View=[{string.Join(',', canViewRoles ?? Array.Empty<string>())}] Edit=[{string.Join(',', canEditRoles ?? Array.Empty<string>())}]"
            });
            return RedirectToAction(nameof(Permissoes));
        }
    }
}
