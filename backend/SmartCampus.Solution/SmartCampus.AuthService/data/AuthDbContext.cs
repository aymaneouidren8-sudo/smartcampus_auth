using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartCampus.AuthService.Models;

namespace SmartCampus.AuthService.data
{
    // On précise que notre DbContext gère des entités de type ApplicationUser
    public class AuthDbContext : IdentityDbContext<UserAccount>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        // On ajoute notre table de journalisation (Logs)
        public DbSet<SystemLog> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // C'est ici que l'on pourrait personnaliser le nom des tables de base 
            // si on ne veut pas des noms par défaut de Microsoft (ex: "AspNetUsers").
            // builder.Entity<ApplicationUser>().ToTable("Users");
        }
    }
}
