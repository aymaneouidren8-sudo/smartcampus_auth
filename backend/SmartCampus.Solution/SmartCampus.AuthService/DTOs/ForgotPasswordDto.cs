using System.ComponentModel.DataAnnotations;

namespace SmartCampus.AuthService.DTOs
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}