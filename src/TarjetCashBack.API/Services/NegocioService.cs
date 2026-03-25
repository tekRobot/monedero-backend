using Microsoft.EntityFrameworkCore;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Data;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public class NegocioService : INegocioService
{
    private readonly AppDbContext _context;

    public NegocioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<NegocioDto>> GetNegocioAsync(long negocioId)
    {
        var negocio = await _context.Negocios
            .FirstOrDefaultAsync(n => n.NegocioId == negocioId);

        if (negocio is null)
            return ServiceResult<NegocioDto>.Error("Negocio no encontrado.");

        return ServiceResult<NegocioDto>.Success(new NegocioDto
        {
            NegocioId             = negocio.NegocioId,
            NegocioIdTarjet       = negocio.NegocioIdTarjet,
            NegocioNombre         = negocio.NegocioNombre.Trim(),
            NegocioApellidos      = negocio.NegocioApellidos?.Trim(),
            NegocioDesc           = negocio.NegocioDesc?.Trim(),
            NegocioTipo           = negocio.NegocioTipo.Trim(),
            NegocioModo           = negocio.NegocioModo.Trim(),
            NegocioActivo         = negocio.NegocioActivo,
            NegocioMiembro        = negocio.NegocioMiembro,
            NegocioVigencia       = negocio.NegocioVigencia,
            ReglasAcumulable      = negocio.ReglasAcumulable,
            ReglasObservaciones   = negocio.ReglasObservaciones?.Trim(),
            NegocioImagenUrl      = negocio.NegocioImagenUrl?.Trim(),
            NegocioIconoSellosUrl = negocio.NegocioIconoSellosUrl?.Trim(),
            NegocioColor1         = negocio.NegocioColor1?.Trim(),
            NegocioColor2         = negocio.NegocioColor2?.Trim()
        });
    }
}
