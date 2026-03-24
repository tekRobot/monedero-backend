using Microsoft.EntityFrameworkCore;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Data;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioTelefono != null &&
                                      u.UsuarioTelefono.Trim() == request.Telefono.Trim());

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.UsuarioPass))
            return ServiceResult<LoginResponseDto>.Error("Teléfono o contraseña incorrectos.");

        if (usuario.UsuarioActivo == 0)
            return ServiceResult<LoginResponseDto>.Error("El usuario se encuentra inactivo.");

        var response = new LoginResponseDto
        {
            UsuarioId       = usuario.UsuarioId,
            NegocioId       = usuario.NegocioId,
            Titular         = usuario.Titular,
            IdTitular       = usuario.IdTitular,
            UsuarioNombre   = usuario.UsuarioNombre.Trim(),
            UsuarioApellido = usuario.UsuarioApellido?.Trim(),
            UsuarioRol      = usuario.UsuarioRol?.Trim(),
            UsuarioTelefono = usuario.UsuarioTelefono?.Trim(),
            UsuarioActivo   = usuario.UsuarioActivo,
            TipoUsuario     = ResolverTipoUsuario(usuario.UsuarioRol)
        };

        return ServiceResult<LoginResponseDto>.Success(response);
    }

    private static string ResolverTipoUsuario(string? rol) =>
        rol?.Trim().ToUpper() switch
        {
            "ADMIN" or "ADM" => "Admin",
            _ => "Cliente"
        };
}
