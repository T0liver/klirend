namespace DTO;
using System.ComponentModel.DataAnnotations;

public class LoginDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, MinLength(3)]
    public string Password { get; set; } = string.Empty;
}
public class RegistrationDTO
{
    [Required]
    [RegularExpression(@"^[\w.\-]{2,18}$", ErrorMessage = "Invalid username.")]
    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, MinLength(3)]
    public string Password { get; set; } = string.Empty;
    [Compare(nameof(Password))]
    public string Password2 { get; set; } = string.Empty;
}
