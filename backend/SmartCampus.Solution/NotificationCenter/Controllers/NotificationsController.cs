using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationCenter.Data;

namespace NotificationCenter.Controllers
{
    // ==============================================================================
    // GESTIONNAIRE D'HISTORIQUE DES NOTIFICATIONS
    // Rôle : Permet au Frontend React de consulter et mettre à jour le statut (IsRead)
    // ==============================================================================
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationDbContext _dbContext;

        public NotificationsController(NotificationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/notifications/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserHistory(string userId)
        {
            // On récupère les 50 dernières notifications de l'utilisateur
            var notifications = await _dbContext.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

            return Ok(notifications);
        }

        // PATCH: api/notifications/{id}/read
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notif = await _dbContext.Notifications.FindAsync(id);
            if (notif == null) return NotFound();

            notif.IsRead = true;
            await _dbContext.SaveChangesAsync();

            return NoContent(); // 204: Succès, pas de contenu à renvoyer
        }

        // PATCH: api/notifications/user/{userId}/read-all
        [HttpPatch("user/{userId}/read-all")]
        public async Task<IActionResult> MarkAllAsRead(string userId)
        {
            var unreadNotifs = await _dbContext.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notif in unreadNotifs)
            {
                notif.IsRead = true;
            }

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}