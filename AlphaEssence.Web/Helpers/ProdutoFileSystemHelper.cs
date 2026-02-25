using System.Linq;
using Microsoft.AspNetCore.Hosting;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Web.Helpers
{
    public static class ProdutoFileSystemHelper
    {
        /// <summary>
        /// Tenta resolver a imagem principal do produto procurando no sistema de arquivos.
        /// Se a URL apontar para uma pasta ou estiver quebrada, tenta achar uma imagem válida.
        /// </summary>
        public static void ResolverImagemPrincipal(Produto p, IWebHostEnvironment env)
        {
            if (p == null || env == null || string.IsNullOrWhiteSpace(env.WebRootPath)) return;

            // Se já tem extensão (.jpg, .png) explícita e válida, assume ok
            if (!string.IsNullOrEmpty(p.ImagemPrincipal) && (
                p.ImagemPrincipal.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) || 
                p.ImagemPrincipal.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                p.ImagemPrincipal.EndsWith(".webp", System.StringComparison.OrdinalIgnoreCase))) return;

            string? targetPath = null;
            string relPath = "";

            // 1. Tenta path direto
            if (!string.IsNullOrWhiteSpace(p.ImagemPrincipal))
            {
                var r = p.ImagemPrincipal.TrimStart('/', '\\');
                var f = System.IO.Path.Combine(env.WebRootPath, r);
                if (System.IO.Directory.Exists(f)) 
                { 
                    targetPath = f; 
                    relPath = r; 
                }
            }

            // 2. Fallback por nome (Fuzzy Search)
            // Se não achou pasta direta, procura por pastas com nome similar
            if (string.IsNullOrEmpty(targetPath) && !string.IsNullOrWhiteSpace(p.Nome))
            {
                try 
                {
                    var imgRoot = System.IO.Path.Combine(env.WebRootPath, "img");
                    if (System.IO.Directory.Exists(imgRoot))
                    {
                        var catDirs = System.IO.Directory.GetDirectories(imgRoot);
                        foreach(var cat in catDirs) 
                        {
                            var prodDirs = System.IO.Directory.GetDirectories(cat);
                            foreach(var pd in prodDirs) 
                            {
                                var dName = System.IO.Path.GetFileName(pd);
                                if (SaoNomesSimilares(dName, p.Nome)) 
                                {
                                    targetPath = pd;
                                    relPath = System.IO.Path.GetRelativePath(env.WebRootPath, pd).Replace("\\", "/");
                                    // NÃO atualiza p.ImagemPrincipal aqui, espera achar arquivo
                                    goto Found;
                                }
                            }
                        }
                    }
                } 
                catch { /* Ignore IO errors */ }
            }

            Found:
            // 3. Se temos uma pasta alvo, tenta pegar a 1ª imagem disponível
            if (!string.IsNullOrEmpty(targetPath))
            {
                try 
                {
                    // Tenta subpastas (sabores) - pega o primeiro sabor
                    var sub = System.IO.Directory.GetDirectories(targetPath);
                    if (sub.Any()) 
                    {
                        var firstFlavor = sub[0];
                        var imgs = System.IO.Directory.GetFiles(firstFlavor, "*.*")
                            .Where(s => s.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) || 
                                        s.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                                        s.EndsWith(".webp", System.StringComparison.OrdinalIgnoreCase))
                            .ToList();
                        
                        if (imgs.Any()) 
                        {
                            var fName = System.IO.Path.GetFileName(firstFlavor);
                            var iName = System.IO.Path.GetFileName(imgs[0]);
                            p.ImagemPrincipal = $"/{relPath}/{fName}/{iName}";
                        }
                    } 
                    else 
                    {
                        // Tenta imagens na raiz da pasta do produto
                        var imgs = System.IO.Directory.GetFiles(targetPath, "*.*")
                            .Where(s => s.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) || 
                                        s.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) || 
                                        s.EndsWith(".webp", System.StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        if (imgs.Any()) 
                        {
                            var iName = System.IO.Path.GetFileName(imgs[0]);
                            p.ImagemPrincipal = $"/{relPath}/{iName}";
                        }
                    }
                } 
                catch { /* Ignore IO errors */ }
            }
        }

        public static bool SaoNomesSimilares(string dirName, string prodName)
        {
            if (string.IsNullOrWhiteSpace(dirName) || string.IsNullOrWhiteSpace(prodName)) return false;
            
            string Normalize(string s) => System.Text.RegularExpressions.Regex.Replace(s, @"[^a-zA-Z0-9]", "").ToLower();
            
            var nDir = Normalize(dirName);
            var nProd = Normalize(prodName);

            // Ex: "PowerProteinBar90g" contem "PowerProteinBar" ou vice-versa
            return nDir.Contains(nProd) || nProd.Contains(nDir);
        }
    }
}

