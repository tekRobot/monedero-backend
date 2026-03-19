namespace TarjetCashBack.API.Models.Entities;

public class SaldoDetalle
{
    public long SaldoDetId { get; set; }
    public long UsuarioId { get; set; }
    public long TransaccionId { get; set; }
    public decimal SaldoDetAsignado { get; set; }
    public decimal SaldoDetConsumido { get; set; }
    public DateTime SaldoDetFecha { get; set; }

    // Navigation
    public Usuario Usuario { get; set; } = null!;
    public Transaccion Transaccion { get; set; } = null!;
}
