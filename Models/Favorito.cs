namespace TheLearningChildTale.RazorPages.Models;

/// <summary>
/// Favorito de un visitante. El visitante se identifica con una cookie anónima,
/// sin necesidad de registro ni de cuentas de usuario.
/// </summary>
public class Favorito
{
    public string VisitanteId { get; set; } = string.Empty;
    public string CuentoId { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }

    public Cuento Cuento { get; set; } = null!;
}
