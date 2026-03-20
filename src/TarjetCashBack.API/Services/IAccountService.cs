using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public interface IAccountService
{
    Task<ServiceResult<EstadoCuentaResponseDto>> GetEstadoCuentaAsync(long usuarioId);
    Task<ServiceResult<AbonarSaldoResponseDto>> AbonarSaldoAsync(AbonarSaldoRequestDto request);
    Task<ServiceResult<RestarSaldoResponseDto>> RestarSaldoAsync(RestarSaldoRequestDto request);
}
