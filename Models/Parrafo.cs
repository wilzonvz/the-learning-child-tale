namespace TheLearningChildTale.RazorPages.Models;

/// <summary>
/// Párrafo de un cuento. Cada párrafo se resalta por separado en el lector de voz.
/// </summary>
public class Parrafo
{
    public int Id { get; set; }
    public string CuentoId { get; set; } = string.Empty;
    public int Orden { get; set; }
    public string Texto { get; set; } = string.Empty;

    public Cuento Cuento { get; set; } = null!;
}
