namespace TarjetCashBack.API.Models.DTOs;

public class EstadoCuentaResponseDto
{
    public UsuarioEstadoDto Usuario { get; set; } = null!;
    public List<TransaccionEstadoDto> Transacciones { get; set; } = [];
}

public class UsuarioEstadoDto
{
    public long UsuarioId { get; set; }
    public short Titular { get; set; }
    public long? IdTitular { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public string? UsuarioApellido { get; set; }
    public string? UsuarioTelefono { get; set; }
    public long NegocioId { get; set; }
    public decimal MontoDisponible { get; set; }
    public decimal MontoUtilizado { get; set; }
}

public class TransaccionEstadoDto
{
    public long TransaccionId { get; set; }
    public long UsuarioId { get; set; }
    public string TransaccionTipo { get; set; } = null!;
    public decimal? TransaccionCant { get; set; }
    public DateTime TransaccionFecha { get; set; }
    public decimal TransaccionImporte { get; set; }
    public string? TransaccionNoReferen { get; set; }
    public string? TransaccionRefCanje { get; set; }
    public string? TransaccionFolioTick { get; set; }
    public string? TransaccionSucursal { get; set; }
}
