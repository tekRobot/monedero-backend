namespace TarjetCashBack.API.Models.Entities;

public class Transaccion
{
    public long TransaccionId { get; set; }
    public long UsuarioId { get; set; }
    public string TransaccionTipo { get; set; } = null!;
    public decimal? TransaccionCant { get; set; }
    public DateTime TransaccionFecha { get; set; }
    public decimal TransaccionImporte { get; set; }
    public string? TransaccionNoReferen { get; set; }
    public string? TransaccionUtil { get; set; }
    public string? TransaccionRefCanje { get; set; }
    public string? TransaccionFolioTick { get; set; }
    public string? TransaccionSucursal { get; set; }

    // Navigation
    public Usuario Usuario { get; set; } = null!;
    public ICollection<SaldoDetalle> SaldosDetalle { get; set; } = new List<SaldoDetalle>();
}
