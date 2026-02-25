using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;
using AlphaEssence.Web.Services;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Application.Services;


// Configurar timezone do Brasil (Horário de Brasília)
TimeZoneInfo brasiliaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");

var builder = WebApplication.CreateBuilder(args);

// ====================
// MVC Controllers + Views
// ====================
builder.Services.AddControllersWithViews();

// ====================
// Infra/Serviços do aplicativo
// ====================
// builder.Services.AddInfrastructure(builder.Configuration); // MODO HÍBRIDO: Vamos desativar o Identity local

// Configuração de Cookies manual para desvincular do Identity local
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";
        options.AccessDeniedPath = "/Home/AcessoNegado";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax; // Lax para facilitar redirects, mas seguro
    });

builder.Services.AddAuthorization(options =>
{
    // Policies baseadas em Claims (JWT)
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Administrador"));
    options.AddPolicy("Manager", policy => policy.RequireRole("Administrador", "Gerente"));

    // Claims-based Permissions (Vêm do JWT injetado no principal)
    options.AddPolicy("PodeVisualizarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosView));
    options.AddPolicy("PodeCriarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosCreate));
    options.AddPolicy("PodeEditarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosEdit));
    options.AddPolicy("PodeExcluirProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosDelete));

    // Categorias
    options.AddPolicy("PodeVisualizarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasView));
    options.AddPolicy("PodeCriarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasCreate));
    options.AddPolicy("PodeEditarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasEdit));
    options.AddPolicy("PodeExcluirCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasDelete));

    // Estoque
    options.AddPolicy("PodeVisualizarEstoque", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.EstoqueView));
    options.AddPolicy("PodeEditarEstoque", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.EstoqueEdit));

    // Promocoes
    options.AddPolicy("PodeVisualizarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesView));
    options.AddPolicy("PodeCriarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesCreate));
    options.AddPolicy("PodeEditarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesEdit));
    options.AddPolicy("PodeExcluirPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesDelete));

    // Banners
    options.AddPolicy("PodeVisualizarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersView));
    options.AddPolicy("PodeCriarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersCreate));
    options.AddPolicy("PodeEditarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersEdit));
    options.AddPolicy("PodeExcluirBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersDelete));

    // Usuarios e Relatorios
    options.AddPolicy("PodeVisualizarDashboard", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.DashboardView));
    options.AddPolicy("PodeVisualizarRelatorios", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.RelatoriosView));

    // Usuarios (CRUD)
    options.AddPolicy("PodeVisualizarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosView));
    options.AddPolicy("PodeCriarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosCreate));
    options.AddPolicy("PodeEditarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosEdit));
    options.AddPolicy("PodeExcluirUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosDelete));
    options.AddPolicy("PodeGerenciarPermissoes", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PermissoesGerenciar));
});

// Registra o Novo WebAuthService que fala com a API
builder.Services.AddScoped<IAuthService, WebAuthService>();
builder.Services.AddTransient<AuthHeaderHandler>();

// Registra o ApiClient com o Handler de InjeÃ§Ã£o de JWT
builder.Services.AddHttpClient<IApiClient, ApiClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5081");
})
.AddHttpMessageHandler<AuthHeaderHandler>();

// Adaptadores p/ Interfaces Legadas que agora falam com a API
builder.Services.AddScoped<IAuditService, ApiAuditService>();
builder.Services.AddScoped<IPermissionService, ApiPermissionService>();
builder.Services.AddScoped<IOrderService, ApiOrderService>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();

// builder.Services.AddScoped<ISettingsService, ...>(); // Disponibilizar via API se necessÃ¡rio
// builder.Services.AddScoped<IPromotionsService, ...>(); // Migrado p/ IApiClient direto nos controllers

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed Database (Removido do Web - API cuida disso)
/*
using (var scope = app.Services.CreateScope())
{
    // ... logic moved to API seeder ...
}
*/

try
{
    var _ = app.Services; // Test access
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] App built successfully. Services accessible.\n");
}
catch (Exception ex)
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] App built but Services threw: {ex.Message}\n");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ====================
// Pipeline HTTP
// ====================
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// ====================
// Rotas MVC padrão
// ====================


app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

try
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] Starting app.Run()...\n");
    app.Run();
}
catch (Exception ex)
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] app.Run() failed: {ex}\n");
    throw;
}


