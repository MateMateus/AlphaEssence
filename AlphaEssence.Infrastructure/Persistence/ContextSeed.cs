using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Infrastructure.Entities;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AlphaEssence.Infrastructure.Persistence
{
    public static class ContextSeed
    {
        public static async Task SeedRolesAsync(Microsoft.AspNetCore.Identity.UserManager<AppUser> userManager, Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole> roleManager)
        {
            // Check and create Roles
            string[] roles = { "Administrador", "Gerente", "Usuario" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new Microsoft.AspNetCore.Identity.IdentityRole(role));
            }

            var allPermissions = new[] {
                AlphaEssence.Application.Constants.Permissions.ProdutosView, AlphaEssence.Application.Constants.Permissions.ProdutosCreate, AlphaEssence.Application.Constants.Permissions.ProdutosEdit, AlphaEssence.Application.Constants.Permissions.ProdutosDelete,
                AlphaEssence.Application.Constants.Permissions.CategoriasView, AlphaEssence.Application.Constants.Permissions.CategoriasCreate, AlphaEssence.Application.Constants.Permissions.CategoriasEdit, AlphaEssence.Application.Constants.Permissions.CategoriasDelete,
                AlphaEssence.Application.Constants.Permissions.EstoqueView, AlphaEssence.Application.Constants.Permissions.EstoqueEdit,
                AlphaEssence.Application.Constants.Permissions.PromocoesView, AlphaEssence.Application.Constants.Permissions.PromocoesCreate, AlphaEssence.Application.Constants.Permissions.PromocoesEdit, AlphaEssence.Application.Constants.Permissions.PromocoesDelete,
                AlphaEssence.Application.Constants.Permissions.BannersView, AlphaEssence.Application.Constants.Permissions.BannersCreate, AlphaEssence.Application.Constants.Permissions.BannersEdit, AlphaEssence.Application.Constants.Permissions.BannersDelete,
                AlphaEssence.Application.Constants.Permissions.DashboardView, AlphaEssence.Application.Constants.Permissions.RelatoriosView,
                AlphaEssence.Application.Constants.Permissions.UsuariosView, AlphaEssence.Application.Constants.Permissions.UsuariosCreate, AlphaEssence.Application.Constants.Permissions.UsuariosEdit, AlphaEssence.Application.Constants.Permissions.UsuariosDelete,
                AlphaEssence.Application.Constants.Permissions.PermissoesGerenciar
            };

            var gerentePermissions = new[] {
                AlphaEssence.Application.Constants.Permissions.ProdutosView, AlphaEssence.Application.Constants.Permissions.ProdutosCreate, AlphaEssence.Application.Constants.Permissions.ProdutosEdit, AlphaEssence.Application.Constants.Permissions.ProdutosDelete,
                AlphaEssence.Application.Constants.Permissions.CategoriasView, AlphaEssence.Application.Constants.Permissions.CategoriasCreate, AlphaEssence.Application.Constants.Permissions.CategoriasEdit, AlphaEssence.Application.Constants.Permissions.CategoriasDelete,
                AlphaEssence.Application.Constants.Permissions.EstoqueView, AlphaEssence.Application.Constants.Permissions.EstoqueEdit,
                AlphaEssence.Application.Constants.Permissions.PromocoesView, AlphaEssence.Application.Constants.Permissions.PromocoesCreate, AlphaEssence.Application.Constants.Permissions.PromocoesEdit, AlphaEssence.Application.Constants.Permissions.PromocoesDelete,
                AlphaEssence.Application.Constants.Permissions.BannersView, AlphaEssence.Application.Constants.Permissions.BannersCreate, AlphaEssence.Application.Constants.Permissions.BannersEdit, AlphaEssence.Application.Constants.Permissions.BannersDelete,
                AlphaEssence.Application.Constants.Permissions.DashboardView, AlphaEssence.Application.Constants.Permissions.RelatoriosView
            };

            var adminRole = await roleManager.FindByNameAsync("Administrador");
            if (adminRole != null)
            {
                var currentClaims = await roleManager.GetClaimsAsync(adminRole);
                foreach (var p in allPermissions)
                {
                    if (!currentClaims.Any(c => c.Type == "Permission" && c.Value == p))
                        await roleManager.AddClaimAsync(adminRole, new System.Security.Claims.Claim("Permission", p));
                }
            }

            var gerenteRole = await roleManager.FindByNameAsync("Gerente");
            if (gerenteRole != null)
            {
                var currentClaims = await roleManager.GetClaimsAsync(gerenteRole);
                foreach (var p in gerentePermissions)
                {
                    if (!currentClaims.Any(c => c.Type == "Permission" && c.Value == p))
                        await roleManager.AddClaimAsync(gerenteRole, new System.Security.Claims.Claim("Permission", p));
                }
            }

            // Remove unwanted roles
            string[] rolesParaRemover = { "Admin", "User", "Manager" };
            foreach (var roleName in rolesParaRemover)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    await roleManager.DeleteAsync(role);
                }
            }

            // Seed Admin
            var adminUser = await userManager.FindByEmailAsync("admin@alpha.local");
            if (adminUser == null)
            {
                var admin = new AppUser
                {
                    UserName = "admin@alpha.local",
                    Email = "admin@alpha.local",
                    Nome = "Administrador",
                    EmailConfirmed = true,
                    DataCadastro = new DateTime(2025, 01, 01),
                    Cidade = "São Paulo",
                    Estado = "SP"
                };
                await userManager.CreateAsync(admin, "1234567");
                await userManager.AddToRoleAsync(admin, "Administrador");
            }

            // Seed Gerente
            var gerenteUser = await userManager.FindByEmailAsync("gerente@alpha.local");
            if (gerenteUser == null)
            {
                var gerente = new AppUser
                {
                    UserName = "gerente@alpha.local",
                    Email = "gerente@alpha.local",
                    Nome = "Gerente",
                    EmailConfirmed = true,
                    DataCadastro = new DateTime(2025, 01, 01)
                };
                await userManager.CreateAsync(gerente, "123456");
                await userManager.AddToRoleAsync(gerente, "Gerente");
            }

            // Seed Usuario
            var comonUser = await userManager.FindByEmailAsync("usuario@alpha.local");
            if (comonUser == null)
            {
                var usuario = new AppUser
                {
                    UserName = "usuario@alpha.local",
                    Email = "usuario@alpha.local",
                    Nome = "Usuário Comum",
                    EmailConfirmed = true,
                    DataCadastro = new DateTime(2025, 01, 01)
                };
                await userManager.CreateAsync(usuario, "123456");
                await userManager.AddToRoleAsync(usuario, "Usuario");
            }
        }

        public static async Task SeedPermissionsAsync(AlphaEssenceContext context)
        {
            if (!context.PermissoesCargos.Any())
            {
                var permissions = new List<PermissaoCargo>
                {
                    // PERMISSÕES ADMINISTRATIVAS
                    new PermissaoCargo { Key = "Admin.Permissoes",  CanViewRoles = new(){"Administrador"}, CanEditRoles = new(){"Administrador"} },
                    new PermissaoCargo { Key = "Admin.Contas",      CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador"} },
                    new PermissaoCargo { Key = "Admin.Relatorios",  CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissaoCargo { Key = "Admin.Configuracoes", CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissaoCargo { Key = "Admin.Integracoes", CanViewRoles = new(){"Administrador"}, CanEditRoles = new(){"Administrador"} },
                    new PermissaoCargo { Key = "Admin.Logs",        CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissaoCargo { Key = "Admin.Cupons",      CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    
                    // PERMISSÕES DO GERENTE
                    new PermissaoCargo { Key = "Gerente.Index",     CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissaoCargo { Key = "Gerente.Produtos",  CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissaoCargo { Key = "Gerente.Cupons",    CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissaoCargo { Key = "Gerente.Banners",   CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissaoCargo { Key = "Gerente.Usuarios",  CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                };

                await context.PermissoesCargos.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }
        }

        public static async Task SeedProductCostsAsync(AlphaEssenceContext context)
        {
            // SeedProductCostsAsync is obsolete as values and stock are preserved
            // Empty body
            await Task.CompletedTask;
        }
    }
}
