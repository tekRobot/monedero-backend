using Microsoft.AspNetCore.Mvc;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Services;

namespace TarjetCashBack.API.Controllers;

[ApiController]
[Route("api/negocios")]
public class NegociosController : ControllerBase
{
    private readonly INegocioService _negocioService;

    public NegociosController(INegocioService negocioService)
    {
        _negocioService = negocioService;
    }

    [HttpGet("{negocioId}")]
    public async Task<IActionResult> GetNegocio(long negocioId)
    {
        var result = await _negocioService.GetNegocioAsync(negocioId);

        if (!result.IsSuccess)
            return NotFound(ApiResponse<NegocioDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<NegocioDto>.Ok("Consulta realizada correctamente.", result.Data!));
    }
}
