using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> LoginAsync(LoginRequestDto request);
}
