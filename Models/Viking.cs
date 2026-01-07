using System.ComponentModel.DataAnnotations;

namespace VikingsValhalla.Models;

public class Viking
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue)]
    public int NumeroBatallasGanadas { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int AniosServicio { get; set; }

    public bool SacrificiosADioses { get; set; }

    public bool HazañaEspecial { get; set; }

    [Required]
    [StringLength(50, ErrorMessage = "El arma favorita no puede exceder 50 caracteres.")]
    public string ArmaFavorita { get; set; } = string.Empty;

    [Required]
    public NivelHonor NivelHonor { get; set; }

    [Required]
    [StringLength(255, ErrorMessage = "La causa de muerte no puede exceder 255 caracteres.")]
    public string CausaMuerteGloriosa { get; set; } = string.Empty;

    [Required]
    public CategoriaDios CategoriaDios { get; set; }

    // Calculated properties
    public string Categoria { get; set; } = string.Empty;
    public int PuntajeTotal { get; set; }
    public bool Aprobado { get; set; }
}

public enum NivelHonor
{
    Bajo,
    Medio,
    Alto
}

public enum CategoriaDios
{
    GuerrerosDeThor,
    GuerrerosDeFreyja,
    GuerrerosDeOdin
}