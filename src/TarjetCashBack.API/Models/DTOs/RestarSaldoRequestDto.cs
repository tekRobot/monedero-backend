namespace TarjetCashBack.API.Models.DTOs;

public class RestarSaldoRequestDto
{
    public long UsuarioId { get; set; }
    public decimal Importe { get; set; }
    public string? FolioTick { get; set; }
    public string? Sucursal { get; set; }
}
