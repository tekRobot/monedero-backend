namespace TarjetCashBack.API.Models.Entities;

public class Negocio
{
    public long NegocioId { get; set; }
    public long NegocioIdTarjet { get; set; }
    public string? NegocioDesc { get; set; }
    public string NegocioNombre { get; set; } = null!;
    public string? NegocioApellidos { get; set; }
    public DateTime NegocioMiembro { get; set; }
    public short NegocioActivo { get; set; }
    public string NegocioTipo { get; set; } = null!;
    public DateTime? NegocioVigencia { get; set; }
    public string? NegocioImagenUrl { get; set; }
    public string? NegocioIconoSellosUrl { get; set; }
    public string? NegocioColor1 { get; set; }
    public string? NegocioColor2 { get; set; }
    public bool ReglasAcumulable { get; set; }
    public string? ReglasObservaciones { get; set; }
    public string NegocioModo { get; set; } = null!;

    // Navigation
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
