namespace TarjetCashBack.API.Models.DTOs;

public class AbonarSaldoRequestDto
{
    public long UsuarioId { get; set; }
    public decimal Importe { get; set; }
}
