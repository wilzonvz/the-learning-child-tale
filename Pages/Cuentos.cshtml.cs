using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Data;
using TheLearningChildTale.RazorPages.Models;
using TheLearningChildTale.RazorPages.Services;

namespace TheLearningChildTale.RazorPages.Pages;

public class CuentosModel(ApplicationDbContext db, FavoritoService favoritos) : PageModel
{
    private static readonly string[] CategoriasValidas =
        ["Tradicionales", "Fábulas", "Aventuras", "Fantasía"];

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Filtro { get; set; }

    public IReadOnlyList<Cuento> Cuentos { get; private set; } = [];
    public HashSet<string> Favoritos { get; private set; } = new();

    public string FiltroActivo =>
        string.IsNullOrWhiteSpace(Filtro) ? "Todos" : Filtro.Trim();

    /// <summary>Filtro ya validado y aplicado a la consulta.</summary>
    public string FiltroAplicado { get; private set; } = "Todos";

    public async Task OnGetAsync()
    {
        Favoritos = await favoritos.ObtenerFavoritosAsync(
            favoritos.ObtenerVisitanteId(HttpContext));

        var consulta = db.Cuentos.AsNoTracking().AsQueryable();
        var filtro = FiltroActivo;

        if (filtro == "Favoritos")
        {
            consulta = consulta.Where(c => Favoritos.Contains(c.Id));
        }
        else if (filtro != "Todos" && !CategoriasValidas.Contains(filtro, StringComparer.Ordinal))
        {
            filtro = "Todos";
        }
        else if (filtro != "Todos")
        {
            consulta = consulta.Where(c => c.Categoria == filtro);
        }

        if (!string.IsNullOrWhiteSpace(Q))
        {
            var termino = Q.Trim().ToLowerInvariant();
            consulta = consulta.Where(c =>
                c.Titulo.ToLower().Contains(termino) ||
                c.TituloEs.ToLower().Contains(termino) ||
                c.Categoria.ToLower().Contains(termino) ||
                c.Resumen.ToLower().Contains(termino));
        }

        FiltroAplicado = filtro;
        Cuentos = await consulta.OrderBy(c => c.Orden).ToListAsync();
    }
}
