using System.ComponentModel.DataAnnotations;

namespace SmartCampus.AuthService.DTOs
{
    // Objet utilisé pour récupérer les informations d'inscription depuis le frontend React
    public class RegisterDto
    {
        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "Le format de l'email est invalide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        // On pourrait ajouter une RegEx ici, mais Identity s'en charge déjà côté serveur
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        // Dans notre contexte, ce sera "Admin", "Professeur" ou "Etudiant"
        public string Role { get; set; } = string.Empty;
    }
}
