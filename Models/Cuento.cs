namespace TheLearningChildTale.RazorPages.Models;

/// <summary>
/// Un cuento del catálogo. Sustituye al objeto del array CUENTOS del proyecto original.
/// </summary>
public class Cuento
{
    public string Id { get; set; } = string.Empty;
    public int Orden { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string TituloEs { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Edad { get; set; } = string.Empty;
    public int Minutos { get; set; }
    public string Emoji { get; set; } = string.Empty;
    public string Color1 { get; set; } = string.Empty;
    public string Color2 { get; set; } = string.Empty;
    public bool Frecuente { get; set; }
    public string Resumen { get; set; } = string.Empty;
    public string Moral { get; set; } = string.Empty;
    public string Fuente { get; set; } = string.Empty;

    public ICollection<Parrafo> Parrafos { get; set; } = new List<Parrafo>();
    public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
}
