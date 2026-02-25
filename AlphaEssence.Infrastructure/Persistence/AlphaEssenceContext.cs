using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.Generic;
using System.Linq;
using System;

namespace AlphaEssence.Infrastructure.Persistence
{
    /// <summary>DbContext do EF Core com Identity.</summary>
    public class AlphaEssenceContext : IdentityDbContext<AppUser>
    {
        public AlphaEssenceContext(DbContextOptions<AlphaEssenceContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        // Users is inherited from IdentityDbContext
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItens { get; set; }
        public DbSet<ProdutoImagem> ProdutoImagens { get; set; }
        public DbSet<Cupom> Cupons { get; set; }
        public DbSet<PermissaoCargo> PermissoesCargos { get; set; }
        public DbSet<ConfiguracaoSistema> Configuracoes { get; set; }
        public DbSet<LogAuditoria> LogsAuditoria { get; set; }
        public DbSet<Banner> Banners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Task 1: Decimal Precision (Financial)
            modelBuilder.Entity<Cupom>().Property(c => c.Percentual).HasPrecision(18, 2);
            modelBuilder.Entity<Pedido>().Property(p => p.Total).HasPrecision(18, 2);
            modelBuilder.Entity<PedidoItem>().Property(pi => pi.PrecoUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<Produto>().Property(s => s.Custo).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Produto>().Property(s => s.Preco).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Produto>().Property(s => s.PrecoPix).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Produto>().ToTable("Produtos");
            
            modelBuilder.Entity<LogAuditoria>().ToTable("LogsAuditoria");
            modelBuilder.Entity<ConfiguracaoSistema>().ToTable("Configuracoes");
            modelBuilder.Entity<PermissaoCargo>().ToTable("PermissoesCargos");

            // Task 2: Value Comparer for Permission Lists (Warning 10620)
            var stringListComparer = new ValueComparer<List<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());
            
            // Re-enable Identity tables by removing Ignore calls
            // Identity tables are required for SignInManager to work correctly

            // Convert Lists to JSON/String for simple storage in SQL Server
            modelBuilder.Entity<PermissaoCargo>()
                .Property(e => e.CanViewRoles)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(stringListComparer);
            
            modelBuilder.Entity<PermissaoCargo>()
                .Property(e => e.CanEditRoles)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(stringListComparer);

            // Renomear tabelas do Identity
            modelBuilder.Entity<AppUser>().ToTable("Usuarios");
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("Cargos");
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("UsuariosCargos");
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("UsuariosClaims");
            
            // Mantenha as outras como padrão ou prefixe com 'Identity_' para organizar
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("Identity_UserLogins");
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("Identity_RoleClaims");
            modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("Identity_UserTokens");
        }
    }
}
