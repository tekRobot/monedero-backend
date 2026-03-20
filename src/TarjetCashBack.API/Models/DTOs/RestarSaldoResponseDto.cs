namespace TarjetCashBack.API.Models.DTOs;

public class RestarSaldoResponseDto
{
    public long TransaccionId { get; set; }
    public long SaldoDetId { get; set; }
    public string Folio { get; set; } = null!;
    public decimal Importe { get; set; }
    public decimal MontoDisponibleActualizado { get; set; }
    public decimal MontoUtilizadoActualizado { get; set; }
    public DateTime Fecha { get; set; }
}
