using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Data;
using TheLearningChildTale.RazorPages.Models;
using TheLearningChildTale.RazorPages.Services;

namespace TheLearningChildTale.RazorPages.Pages;

public class IndexModel(ApplicationDbContext db, FavoritoService favoritos) : PageModel
{
    public IReadOnlyList<Cuento> Frecuentes { get; private set; } = [];
    public HashSet<string> Favoritos { get; private set; } = new();
    public int TotalCuentos { get; private set; }

    public async Task OnGetAsync()
    {
        TotalCuentos = await db.Cuentos.CountAsync();

        Frecuentes = await db.Cuentos
            .AsNoTracking()
            .Where(c => c.Frecuente)
            .OrderBy(c => c.Orden)
            .Take(8)
            .ToListAsync();

        Favoritos = await favoritos.ObtenerFavoritosAsync(
            favoritos.ObtenerVisitanteId(HttpContext));
    }
}
