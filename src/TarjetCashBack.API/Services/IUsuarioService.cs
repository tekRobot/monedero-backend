using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;

namespace TarjetCashBack.API.Services;

public interface IUsuarioService
{
    Task<ServiceResult<RegistrarUsuarioResponseDto>> RegistrarAsync(RegistrarUsuarioRequestDto request);
}
