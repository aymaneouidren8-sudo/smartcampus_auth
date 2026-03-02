using System.ComponentModel.DataAnnotations;

namespace SmartCampus.AuthService.Models
{
    // Représente la table "Logs" du cahier des charges
    public class SystemLog
    {
        [Key]
        public int Id { get; set; }

        // L'ID de l'utilisateur (peut être null si quelqu'un essaie de se connecter avec un email qui n'existe pas)
        public string? UserId { get; set; }

        // Type d'action (ex: "LOGIN_SUCCESS", "LOGIN_FAILED", "REGISTER")
        public string Action { get; set; } = string.Empty;

        // Date et heure exactes de l'événement (en UTC pour éviter les soucis de fuseaux horaires)
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Détails supplémentaires (ex: adresse IP, navigateur, ou cause de l'échec)
        public string? Details { get; set; }
    }
}
