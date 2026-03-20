namespace TarjetCashBack.API.Models.DTOs;

public class RegistrarUsuarioResponseDto
{
    public long UsuarioId { get; set; }
    public long NegocioId { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public string? UsuarioApellido { get; set; }
    public string? UsuarioTelefono { get; set; }
    public string? UsuarioCorreo { get; set; }
    public short Titular { get; set; }
    public DateOnly? UsuarioFechaNacimiento { get; set; }
    public DateTime UsuarioMiembroDesde { get; set; }
}
