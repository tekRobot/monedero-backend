namespace TarjetCashBack.API.Models.DTOs;

public class LoginRequestDto
{
    public string Telefono { get; set; } = null!;
    public string Password { get; set; } = null!;
}
