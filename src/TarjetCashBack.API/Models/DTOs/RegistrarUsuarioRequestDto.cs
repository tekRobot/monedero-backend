namespace TarjetCashBack.API.Models.DTOs;

public class RegistrarUsuarioRequestDto
{
    public long NegocioId { get; set; }
    public short Titular { get; set; }
    public long? IdTitular { get; set; }
    public string UsuarioNombre { get; set; } = null!;
    public string? UsuarioApellido { get; set; }
    public string UsuarioTelefono { get; set; } = null!;
    public string UsuarioPass { get; set; } = null!;
    public string? UsuarioCorreo { get; set; }
    public DateOnly? UsuarioFechaNacimiento { get; set; }
}
