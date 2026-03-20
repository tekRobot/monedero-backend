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
                TransaccionTipo      = t.TransaccionTipo,
                TransaccionCant      = t.TransaccionCant,
                TransaccionFecha     = t.TransaccionFecha,
                TransaccionImporte   = t.TransaccionImporte,
                TransaccionNoReferen = t.TransaccionNoReferen,
                TransaccionRefCanje  = t.TransaccionRefCanje,
                TransaccionFolioTick = t.TransaccionFolioTick,
                TransaccionSucursal  = t.TransaccionSucursal
            })
            .ToListAsync();

        var response = new EstadoCuentaResponseDto
        {
            Usuario = new UsuarioEstadoDto
            {
                UsuarioId       = usuario.UsuarioId,
                Titular         = usuario.Titular,
                IdTitular       = usuario.IdTitular,
                UsuarioNombre   = usuario.UsuarioNombre,
                UsuarioApellido = usuario.UsuarioApellido,
                UsuarioTelefono = usuario.UsuarioTelefono,
                NegocioId       = usuario.NegocioId,
                MontoDisponible = montoDisponible,
                MontoUtilizado  = montoUtilizado
            },
            Transacciones = transacciones
        };

        return ServiceResult<EstadoCuentaResponseDto>.Success(response);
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

        var ahora = DateTime.Now;

        long transaccionId = await _context.Transacciones.AnyAsync()
            ? await _context.Transacciones.MaxAsync(t => t.TransaccionId) + 1
            : 1L;

        long saldoDetId = await _context.SaldosDetalle.AnyAsync()
            ? await _context.SaldosDetalle.MaxAsync(s => s.SaldoDetId) + 1
            : 1L;

        var transaccion = new Transaccion
        {
            TransaccionId        = transaccionId,
            UsuarioId            = usuario.UsuarioId,
            TransaccionTipo      = "A",
            TransaccionFecha     = ahora,
            TransaccionImporte   = request.Importe,
            TransaccionNoReferen = GenerarFolio("AB"),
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

        // El saldo siempre se descuenta del titular
        var titular = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuario.IdTitular);

        if (titular is null)
            return ServiceResult<RestarSaldoResponseDto>.Error("No se encontró el titular asociado al usuario.");

        if (titular.MontoDisponible < request.Importe)
            return ServiceResult<RestarSaldoResponseDto>.Error("Saldo insuficiente.");

        var ahora = DateTime.Now;

        long transaccionId = await _context.Transacciones.AnyAsync()
            ? await _context.Transacciones.MaxAsync(t => t.TransaccionId) + 1
            : 1L;

        long saldoDetId = await _context.SaldosDetalle.AnyAsync()
            ? await _context.SaldosDetalle.MaxAsync(s => s.SaldoDetId) + 1
            : 1L;

        var transaccion = new Transaccion
        {
            TransaccionId        = transaccionId,
            UsuarioId            = usuario.UsuarioId,
            TransaccionTipo      = "C",
            TransaccionFecha     = ahora,
            TransaccionImporte   = request.Importe,
            TransaccionNoReferen = GenerarFolio("CR"),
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

        // Solo se actualiza el saldo del titular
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

    private static string GenerarFolio(string prefijo)
    {
        const string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var rng    = Random.Shared;
        var numero = rng.Next(10000, 99999).ToString();
        var sufijo = new string([letras[rng.Next(letras.Length)], letras[rng.Next(letras.Length)]]);
        return $"{prefijo}-{numero}-{sufijo}";
    }
}
