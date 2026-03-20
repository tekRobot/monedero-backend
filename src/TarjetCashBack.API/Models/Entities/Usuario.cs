namespace TarjetCashBack.API.Models.Entities;

public class Usuario
{
    public long UsuarioId { get; set; }
    public long NegocioId { get; set; }
    public short Titular { get; set; }
    public long? IdTitular { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public string? UsuarioApellido { get; set; }
    public string? UsuarioRol { get; set; }
    public string? UsuarioTelefono { get; set; }
    public string? UsuarioPass { get; set; }
    public DateTime UsuarioMiembroDesde { get; set; }
    public short UsuarioActivo { get; set; }
    public DateTime? UsuarioUltLogin { get; set; }
    public string? UsuarioCorreo { get; set; }
    public decimal MontoDisponible { get; set; }
    public decimal MontoUtilizado { get; set; }
    public decimal MontoAcumulados { get; set; }
    public short MontoDetCount { get; set; }
    public DateOnly? UsuarioFechaNacimiento { get; set; }

    // Navigation
    public Negocio Negocio { get; set; } = null!;
    public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
    public ICollection<SaldoDetalle> SaldosDetalle { get; set; } = new List<SaldoDetalle>();
}
