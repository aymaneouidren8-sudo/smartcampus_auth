using System.ComponentModel.DataAnnotations;

namespace SmartCampus.AuthService.DTOs
{
    // Objet utilisé pour la tentative de connexion
    public class LoginDto
    {
        [Required(ErrorMessage = "L'email est requis pour se connecter.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        public string Password { get; set; } = string.Empty;
    }
}
