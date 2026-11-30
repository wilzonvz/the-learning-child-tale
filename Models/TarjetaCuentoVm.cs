namespace TheLearningChildTale.RazorPages.Models;

/// <summary>
/// Datos que necesita la tarjeta parcial para pintar un cuento en cualquier página.
/// </summary>
public sealed record TarjetaCuentoVm(Cuento Cuento, bool EsFavorito, string RutaCuento);

/// <summary>
/// Cuerpo JSON que envía el botón de favorito desde JavaScript.
/// </summary>
public sealed record FavoritoRequest(string? CuentoId);
