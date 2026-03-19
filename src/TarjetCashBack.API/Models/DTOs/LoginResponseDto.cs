namespace TarjetCashBack.API.Models.DTOs;

public class LoginResponseDto
{
    public long UsuarioId { get; set; }
    public long NegocioId { get; set; }
    public short Titular { get; set; }
    public long? IdTitular { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public string? UsuarioApellido { get; set; }
    public string? UsuarioRol { get; set; }
    public string? UsuarioTelefono { get; set; }
    public short UsuarioActivo { get; set; }
    public string TipoUsuario { get; set; } = null!;
}
