using Microsoft.EntityFrameworkCore;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Data;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Models.Entities;

namespace TarjetCashBack.API.Services;

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<RegistrarUsuarioResponseDto>> RegistrarAsync(RegistrarUsuarioRequestDto request)
    {
        var telefonoExiste = await _context.Usuarios
            .AnyAsync(u => u.UsuarioTelefono != null &&
                           u.UsuarioTelefono.Trim() == request.UsuarioTelefono.Trim());

        if (telefonoExiste)
            return ServiceResult<RegistrarUsuarioResponseDto>.Error("Ya existe un usuario registrado con ese teléfono.");

        var negocioExiste = await _context.Negocios
            .AnyAsync(n => n.NegocioId == request.NegocioId);

        if (!negocioExiste)
            return ServiceResult<RegistrarUsuarioResponseDto>.Error("El negocio especificado no existe.");

        if (request.Titular == 0 && request.IdTitular is null)
            return ServiceResult<RegistrarUsuarioResponseDto>.Error("Se requiere IdTitular cuando el usuario no es titular.");

        long nuevoId = await NextId("seq_UsuarioId");
        var ahora = DateTime.Now;

        var usuario = new Usuario
        {
            UsuarioId              = nuevoId,
            NegocioId              = request.NegocioId,
            Titular                = request.Titular,
            IdTitular              = request.Titular == 1 ? nuevoId : request.IdTitular,
            UsuarioNombre          = request.UsuarioNombre,
            UsuarioApellido        = request.UsuarioApellido,
            UsuarioRol             = "CLIE",
            UsuarioTelefono        = request.UsuarioTelefono,
            UsuarioPass            = BCrypt.Net.BCrypt.HashPassword(request.UsuarioPass),
            UsuarioMiembroDesde    = ahora,
            UsuarioActivo          = 1,
            UsuarioUltLogin        = ahora,
            UsuarioCorreo          = request.UsuarioCorreo,
            MontoDisponible        = 0,
            MontoUtilizado         = 0,
            MontoAcumulados        = 0,
            MontoDetCount          = 0,
            UsuarioFechaNacimiento = request.UsuarioFechaNacimiento
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return ServiceResult<RegistrarUsuarioResponseDto>.Success(new RegistrarUsuarioResponseDto
        {
            UsuarioId           = usuario.UsuarioId,
            NegocioId           = usuario.NegocioId,
            UsuarioNombre       = usuario.UsuarioNombre,
            UsuarioApellido     = usuario.UsuarioApellido,
            UsuarioTelefono     = usuario.UsuarioTelefono,
            UsuarioCorreo       = usuario.UsuarioCorreo,
            Titular                  = usuario.Titular,
            UsuarioFechaNacimiento   = usuario.UsuarioFechaNacimiento,
            UsuarioMiembroDesde      = usuario.UsuarioMiembroDesde
        });
    }

    public async Task<ServiceResult<List<ClientePorNegocioDto>>> GetClientesPorNegocioAsync(long negocioId)
    {
        var negocioExiste = await _context.Negocios.AnyAsync(n => n.NegocioId == negocioId);

        if (!negocioExiste)
            return ServiceResult<List<ClientePorNegocioDto>>.Error("El negocio especificado no existe.");

        var clientes = await _context.Usuarios
            .Where(u => u.NegocioId == negocioId)
            .OrderBy(u => u.UsuarioNombre)
            .Select(u => new ClientePorNegocioDto
            {
                UsuarioId              = u.UsuarioId,
                NegocioId              = u.NegocioId,
                Titular                = u.Titular,
                IdTitular              = u.IdTitular,
                UsuarioNombre          = u.UsuarioNombre.Trim(),
                UsuarioApellido        = u.UsuarioApellido != null ? u.UsuarioApellido.Trim() : null,
                UsuarioTelefono        = u.UsuarioTelefono != null ? u.UsuarioTelefono.Trim() : null,
                UsuarioCorreo          = u.UsuarioCorreo != null ? u.UsuarioCorreo.Trim() : null,
                UsuarioFechaNacimiento = u.UsuarioFechaNacimiento
            })
            .ToListAsync();

        return ServiceResult<List<ClientePorNegocioDto>>.Success(clientes);
    }

    private async Task<long> NextId(string sequence)
    {
        var conn = _context.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT NEXT VALUE FOR {sequence}";
        var result = await cmd.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }
}
