using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NotificationCenter.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        // Le propriétaire de la notification
        [Required]
        public string UserId { get; set; } = string.Empty;

        // Pour catégoriser visuellement dans le front-end (ex: icones différentes)
        [Required]
        public string MessageName { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        // Détermine si le point rouge doit s'afficher sur la cloche
        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}