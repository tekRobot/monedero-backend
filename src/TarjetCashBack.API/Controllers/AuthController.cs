using Microsoft.AspNetCore.Mvc;
using TarjetCashBack.API.Common;
using TarjetCashBack.API.Models.DTOs;
using TarjetCashBack.API.Services;

namespace TarjetCashBack.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUsuarioService _usuarioService;

    public AuthController(IAuthService authService, IUsuarioService usuarioService)
    {
        _authService = authService;
        _usuarioService = usuarioService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (!result.IsSuccess)
            return Unauthorized(ApiResponse<LoginResponseDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<LoginResponseDto>.Ok("Login exitoso.", result.Data!));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrarUsuarioRequestDto request)
    {
        var result = await _usuarioService.RegistrarAsync(request);

        if (!result.IsSuccess)
            return BadRequest(ApiResponse<RegistrarUsuarioResponseDto>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<RegistrarUsuarioResponseDto>.Ok("Usuario registrado correctamente.", result.Data!));
    }
}
