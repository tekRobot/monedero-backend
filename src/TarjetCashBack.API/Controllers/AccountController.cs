using Microsoft.AspNetCore.Mvc;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Services;

namespace TarjetCashBack.API.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet("{usuarioId}")]
    public async Task<IActionResult> GetEstadoCuenta(long usuarioId)
    {
        var result = await _accountService.GetEstadoCuentaAsync(usuarioId);

        if (!result.IsSuccess)
            return NotFound(new { message = result.ErrorMessage });

        return Ok(result.Data);
    }

    [HttpPost("credit")]
    public async Task<IActionResult> Credit([FromBody] AbonarSaldoRequestDto request)
    {
        var result = await _accountService.AbonarSaldoAsync(request);

        if (!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage });

        return Ok(result.Data);
    }

    [HttpPost("charge")]
    public async Task<IActionResult> Charge([FromBody] RestarSaldoRequestDto request)
    {
        var result = await _accountService.RestarSaldoAsync(request);

        if (!result.IsSuccess)
            return BadRequest(new { message = result.ErrorMessage });

        return Ok(result.Data);
    }
}
