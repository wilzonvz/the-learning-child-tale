using Microsoft.EntityFrameworkCore;
using TheLearningChildTale.RazorPages.Data;
using TheLearningChildTale.RazorPages.Models;

namespace TheLearningChildTale.RazorPages.Services;

/// <summary>
/// Claves compartidas por el middleware que identifica al visitante.
/// </summary>
public static class Visitante
{
    public const string Cookie = "tlct-visitante";
    public const string ItemHttp = "tlct.visitante";
}

/// <summary>
/// Toda la lógica de favoritos se resuelve en la base de datos (antes era localStorage).
/// </summary>
public sealed class FavoritoService(ApplicationDbContext db)
{
    public string ObtenerVisitanteId(HttpContext contexto) =>
        contexto.Items[Visitante.ItemHttp] as string
        ?? throw new InvalidOperationException("Falta la cookie de visitante.");

    public async Task<HashSet<string>> ObtenerFavoritosAsync(
        string visitanteId,
        CancellationToken cancellationToken = default)
    {
        var ids = await db.Favoritos
            .Where(f => f.VisitanteId == visitanteId)
            .Select(f => f.CuentoId)
            .ToListAsync(cancellationToken);

        return new HashSet<string>(ids, StringComparer.Ordinal);
    }

    /// <summary>
    /// Añade o quita un favorito y devuelve true si ahora está marcado.
    /// </summary>
    public async Task<bool> AlternarAsync(
        string visitanteId,
        string cuentoId,
        CancellationToken cancellationToken = default)
    {
        var existente = await db.Favoritos.FindAsync(
            new object[] { visitanteId, cuentoId }, cancellationToken);

        if (existente is not null)
        {
            db.Favoritos.Remove(existente);
            await db.SaveChangesAsync(cancellationToken);
            return false;
        }

        var existeCuento = await db.Cuentos.AnyAsync(c => c.Id == cuentoId, cancellationToken);
        if (!existeCuento)
        {
            throw new KeyNotFoundException($"No existe el cuento '{cuentoId}'.");
        }

        db.Favoritos.Add(new Favorito
        {
            VisitanteId = visitanteId,
            CuentoId = cuentoId,
            Fecha = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
