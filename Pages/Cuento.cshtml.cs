using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Data;
using TheLearningChildTale.RazorPages.Models;
using TheLearningChildTale.RazorPages.Services;

namespace TheLearningChildTale.RazorPages.Pages;

public class CuentoModel(ApplicationDbContext db, FavoritoService favoritos) : PageModel
{
    public Cuento? Cuento { get; private set; }
    public IReadOnlyList<Parrafo> Parrafos { get; private set; } = [];
    public Cuento? Anterior { get; private set; }
    public Cuento? Siguiente { get; private set; }
    public IReadOnlyList<Cuento> Relacionados { get; private set; } = [];
    public HashSet<string> Favoritos { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(string? id)
    {
        // Acepta tanto /Cuento/three-little-pigs como /Cuento?id=three-little-pigs.
        id ??= Request.Query["id"].ToString();

        var cuento = string.IsNullOrWhiteSpace(id)
            ? null
            : await db.Cuentos
                .AsNoTracking()
                .Include(c => c.Parrafos)
                .FirstOrDefaultAsync(c => c.Id == id);

        if (cuento is null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            ViewData["Title"] = "Cuento no encontrado";
            return Page();
        }

        Cuento = cuento;
        Parrafos = cuento.Parrafos.OrderBy(p => p.Orden).ToList();
        ViewData["Title"] = cuento.Titulo;

        Favoritos = await favoritos.ObtenerFavoritosAsync(
            favoritos.ObtenerVisitanteId(HttpContext));

        Anterior = await db.Cuentos.AsNoTracking()
            .Where(c => c.Orden < cuento.Orden)
            .OrderByDescending(c => c.Orden)
            .FirstOrDefaultAsync();

        Siguiente = await db.Cuentos.AsNoTracking()
            .Where(c => c.Orden > cuento.Orden)
            .OrderBy(c => c.Orden)
            .FirstOrDefaultAsync();

        // Primero los de la misma categoría; si faltan, se completa con otros.
        Relacionados = await db.Cuentos.AsNoTracking()
            .Where(c => c.Id != cuento.Id)
            .OrderBy(c => c.Categoria == cuento.Categoria ? 0 : 1)
            .ThenBy(c => c.Orden)
            .Take(3)
            .ToListAsync();

        return Page();
    }
}
