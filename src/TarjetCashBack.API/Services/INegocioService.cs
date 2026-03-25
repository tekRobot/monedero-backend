using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public interface INegocioService
{
    Task<ServiceResult<NegocioDto>> GetNegocioAsync(long negocioId);
}
