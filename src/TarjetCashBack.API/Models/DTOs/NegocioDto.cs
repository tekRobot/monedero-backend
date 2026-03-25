namespace TarjetCashBack.API.Models.DTOs;

public class NegocioDto
{
    public long NegocioId { get; set; }
    public long NegocioIdTarjet { get; set; }
    public string NegocioNombre { get; set; } = null!;
    public string? NegocioApellidos { get; set; }
    public string? NegocioDesc { get; set; }
    public string NegocioTipo { get; set; } = null!;
    public string NegocioModo { get; set; } = null!;
    public short NegocioActivo { get; set; }
    public DateTime NegocioMiembro { get; set; }
    public DateTime? NegocioVigencia { get; set; }
    public bool ReglasAcumulable { get; set; }
    public string? ReglasObservaciones { get; set; }
    public string? NegocioImagenUrl { get; set; }
    public string? NegocioIconoSellosUrl { get; set; }
    public string? NegocioColor1 { get; set; }
    public string? NegocioColor2 { get; set; }
}
