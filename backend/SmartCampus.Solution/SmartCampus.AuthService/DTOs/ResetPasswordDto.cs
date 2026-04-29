using System.ComponentModel.DataAnnotations;

namespace SmartCampus.AuthService.DTOs
{
    public class ResetPasswordDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est requis.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}