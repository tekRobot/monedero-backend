using Microsoft.AspNetCore.Mvc;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Services;

namespace TarjetCashBack.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsersController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet("{negocioId}")]
    public async Task<IActionResult> GetClientesPorNegocio(long negocioId)
    {
        var result = await _usuarioService.GetClientesPorNegocioAsync(negocioId);

        if (!result.IsSuccess)
            return NotFound(ApiResponse<List<ClientePorNegocioDto>>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<List<ClientePorNegocioDto>>.Ok("Consulta realizada correctamente.", result.Data!));
    }
}
