using Microsoft.EntityFrameworkCore;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Data;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Models.Entities;

namespace TarjetCashBack.API.Services;

public class AccountService : IAccountService
{
    private readonly AppDbContext _context;

    public AccountService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<EstadoCuentaResponseDto>> GetEstadoCuentaAsync(long usuarioId)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);

        if (usuario is null)
            return ServiceResult<EstadoCuentaResponseDto>.Error("Usuario no encontrado.");

        var titular = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuario.IdTitular);

        var montoDisponible = titular?.MontoDisponible ?? usuario.MontoDisponible;
        var montoUtilizado  = titular?.MontoUtilizado  ?? usuario.MontoUtilizado;

        var usuarioIds = await _context.Usuarios
            .Where(u => u.IdTitular == usuario.IdTitular)
            .Select(u => u.UsuarioId)
            .ToListAsync();

        var transacciones = await _context.Transacciones
            .Where(t => usuarioIds.Contains(t.UsuarioId))
            .OrderByDescending(t => t.TransaccionFecha)
            .Select(t => new TransaccionEstadoDto
            {
                TransaccionId        = t.TransaccionId,
                UsuarioId            = t.UsuarioId,
                TransaccionTipo      = t.TransaccionTipo.Trim(),
                TransaccionCant      = t.TransaccionCant,
                TransaccionFecha     = t.TransaccionFecha,
                TransaccionImporte   = t.TransaccionImporte,
                TransaccionNoReferen = t.TransaccionNoReferen != null ? t.TransaccionNoReferen.Trim() : null,
                TransaccionRefCanje  = t.TransaccionRefCanje != null ? t.TransaccionRefCanje.Trim() : null,
                TransaccionFolioTick = t.TransaccionFolioTick != null ? t.TransaccionFolioTick.Trim() : null,
                TransaccionSucursal  = t.TransaccionSucursal != null ? t.TransaccionSucursal.Trim() : null
            })
            .ToListAsync();

        return ServiceResult<EstadoCuentaResponseDto>.Success(new EstadoCuentaResponseDto
        {
            Usuario = new UsuarioEstadoDto
            {
                UsuarioId       = usuario.UsuarioId,
                Titular         = usuario.Titular,
                IdTitular       = usuario.IdTitular,
                UsuarioNombre   = usuario.UsuarioNombre.Trim(),
                UsuarioApellido = usuario.UsuarioApellido?.Trim(),
                UsuarioTelefono = usuario.UsuarioTelefono?.Trim(),
                NegocioId       = usuario.NegocioId,
                MontoDisponible = montoDisponible,
                MontoUtilizado  = montoUtilizado
            },
            Transacciones = transacciones
        });
    }

    public async Task<ServiceResult<AbonarSaldoResponseDto>> AbonarSaldoAsync(AbonarSaldoRequestDto request)
    {
        if (request.Importe <= 0)
            return ServiceResult<AbonarSaldoResponseDto>.Error("El importe debe ser mayor a cero.");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == request.UsuarioId);

        if (usuario is null)
            return ServiceResult<AbonarSaldoResponseDto>.Error("Usuario no encontrado.");

        if (usuario.Titular != 1)
            return ServiceResult<AbonarSaldoResponseDto>.Error("Solo se puede abonar saldo a un usuario titular.");

        var ahora         = DateTime.Now;
        long transaccionId = await NextId("seq_TransaccionId");
        long saldoDetId    = await NextId("seq_SaldoDetId");

        var transaccion = new Transaccion
        {
            TransaccionId        = transaccionId,
            UsuarioId            = usuario.UsuarioId,
            TransaccionTipo      = "A",
            TransaccionFecha     = ahora,
            TransaccionImporte   = request.Importe,
            TransaccionNoReferen = await GenerarFolioUnico("AB"),
            TransaccionRefCanje  = "0",
            TransaccionFolioTick = "0",
            TransaccionSucursal  = "0"
        };

        var saldoDet = new SaldoDetalle
        {
            SaldoDetId        = saldoDetId,
            UsuarioId         = usuario.UsuarioId,
            TransaccionId     = transaccionId,
            SaldoDetAsignado  = request.Importe,
            SaldoDetConsumido = 0,
            SaldoDetFecha     = ahora
        };

        usuario.MontoDisponible += request.Importe;

        _context.Transacciones.Add(transaccion);
        _context.SaldosDetalle.Add(saldoDet);
        await _context.SaveChangesAsync();

        return ServiceResult<AbonarSaldoResponseDto>.Success(new AbonarSaldoResponseDto
        {
            TransaccionId              = transaccionId,
            SaldoDetId                 = saldoDetId,
            Folio                      = transaccion.TransaccionNoReferen!,
            Importe                    = request.Importe,
            MontoDisponibleActualizado = usuario.MontoDisponible,
            Fecha                      = ahora
        });
    }

    public async Task<ServiceResult<RestarSaldoResponseDto>> RestarSaldoAsync(RestarSaldoRequestDto request)
    {
        if (request.Importe <= 0)
            return ServiceResult<RestarSaldoResponseDto>.Error("El importe debe ser mayor a cero.");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == request.UsuarioId);

        if (usuario is null)
            return ServiceResult<RestarSaldoResponseDto>.Error("Usuario no encontrado.");

        var titular = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuario.IdTitular);

        if (titular is null)
            return ServiceResult<RestarSaldoResponseDto>.Error("No se encontró el titular asociado al usuario.");

        if (titular.MontoDisponible < request.Importe)
            return ServiceResult<RestarSaldoResponseDto>.Error("Saldo insuficiente.");

        var ahora         = DateTime.Now;
        long transaccionId = await NextId("seq_TransaccionId");
        long saldoDetId    = await NextId("seq_SaldoDetId");

        var transaccion = new Transaccion
        {
            TransaccionId        = transaccionId,
            UsuarioId            = usuario.UsuarioId,
            TransaccionTipo      = "C",
            TransaccionFecha     = ahora,
            TransaccionImporte   = request.Importe,
            TransaccionNoReferen = await GenerarFolioUnico("CR"),
            TransaccionRefCanje  = "0",
            TransaccionFolioTick = request.FolioTick,
            TransaccionSucursal  = request.Sucursal
        };

        var saldoDet = new SaldoDetalle
        {
            SaldoDetId        = saldoDetId,
            UsuarioId         = usuario.UsuarioId,
            TransaccionId     = transaccionId,
            SaldoDetAsignado  = 0,
            SaldoDetConsumido = request.Importe,
            SaldoDetFecha     = ahora
        };

        titular.MontoDisponible -= request.Importe;
        titular.MontoUtilizado  += request.Importe;

        _context.Transacciones.Add(transaccion);
        _context.SaldosDetalle.Add(saldoDet);
        await _context.SaveChangesAsync();

        return ServiceResult<RestarSaldoResponseDto>.Success(new RestarSaldoResponseDto
        {
            TransaccionId              = transaccionId,
            SaldoDetId                 = saldoDetId,
            Folio                      = transaccion.TransaccionNoReferen!,
            Importe                    = request.Importe,
            MontoDisponibleActualizado = titular.MontoDisponible,
            MontoUtilizadoActualizado  = titular.MontoUtilizado,
            Fecha                      = ahora
        });
    }

    private async Task<string> GenerarFolioUnico(string prefijo)
    {
        const string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var rng = Random.Shared;
        string folio;
        do
        {
            var numero = rng.Next(10000, 99999).ToString();
            var sufijo = new string([letras[rng.Next(letras.Length)], letras[rng.Next(letras.Length)]]);
            folio = $"{prefijo}-{numero}-{sufijo}";
        }
        while (await _context.Transacciones.AnyAsync(t => t.TransaccionNoReferen == folio));

        return folio;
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
