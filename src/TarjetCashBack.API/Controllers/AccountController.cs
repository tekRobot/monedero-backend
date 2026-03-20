using Microsoft.AspNetCore.Mvc;
using TarjetCashBack.API.Common;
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

    [HttpGet("{usuarioId}/balance")]
    public async Task<IActionResult> GetEstadoCuenta(long usuarioId)
    {
        var result = await _accountService.GetEstadoCuentaAsync(usuarioId);

        if (!result.IsSuccess)
            return NotFound(ApiResponse<EstadoCuentaResponseDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<EstadoCuentaResponseDto>.Ok("Consulta realizada correctamente.", result.Data!));
    }

    [HttpPost("wallet/add")]
    public async Task<IActionResult> WalletAdd([FromBody] AbonarSaldoRequestDto request)
    {
        var result = await _accountService.AbonarSaldoAsync(request);

        if (!result.IsSuccess)
            return BadRequest(ApiResponse<AbonarSaldoResponseDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<AbonarSaldoResponseDto>.Ok("Saldo acreditado correctamente.", result.Data!));
    }

    [HttpPost("wallet/redeem")]
    public async Task<IActionResult> WalletRedeem([FromBody] RestarSaldoRequestDto request)
    {
        var result = await _accountService.RestarSaldoAsync(request);

        if (!result.IsSuccess)
            return BadRequest(ApiResponse<RestarSaldoResponseDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<RestarSaldoResponseDto>.Ok("Saldo redimido correctamente.", result.Data!));
    }
}
