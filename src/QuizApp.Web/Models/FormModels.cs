using System.ComponentModel.DataAnnotations;

namespace QuizApp.Web.Models;

public class LoginFormModel
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres.")]
    public string Password { get; set; } = "";
}

public class RegisterFormModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres.")]
    public string Password { get; set; } = "";
}

public class EditProfileFormModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string DisplayName { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; } = "";

    public string? NewPassword { get; set; }
}