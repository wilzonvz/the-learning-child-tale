using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TheLearningChildTale.RazorPages.Models;
using TheLearningChildTale.RazorPages.Services;

namespace TheLearningChildTale.RazorPages.Pages;

/// <summary>
/// Endpoint POST usado por site.js para marcar/desmarcar favoritos en la BD.
/// </summary>
[ValidateAntiForgeryToken]
public class FavoritoModel(FavoritoService favoritos) : PageModel
{
    private static readonly JsonSerializerOptions OpcionesJson = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IActionResult> OnPostAsync()
    {
        FavoritoRequest? solicitud;
        try
        {
            solicitud = await JsonSerializer.DeserializeAsync<FavoritoRequest>(
                Request.Body, OpcionesJson);
        }
        catch (JsonException)
        {
            return BadRequest(new { error = "JSON no válido." });
        }

        if (string.IsNullOrWhiteSpace(solicitud?.CuentoId))
        {
            return BadRequest(new { error = "Falta el identificador del cuento." });
        }

        try
        {
            var activado = await favoritos.AlternarAsync(
                favoritos.ObtenerVisitanteId(HttpContext),
                solicitud.CuentoId);

            return new JsonResult(new { favorito = activado });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Cuento no encontrado." });
        }
    }
}
