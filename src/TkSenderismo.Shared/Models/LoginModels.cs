using System.ComponentModel.DataAnnotations;

namespace TkSenderismo.Shared.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "El correo electrónico es requerido")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? ErrorMessage { get; set; }
    public SenderistaDto? Senderista { get; set; }
    public AgrupacionDto? Agrupacion { get; set; }
}
