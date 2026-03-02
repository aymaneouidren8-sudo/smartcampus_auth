using Microsoft.AspNetCore.Identity;

namespace SmartCampus.AuthService.Models
{
    // On hérite de IdentityUser pour bénéficier de toute la machinerie Microsoft
    public class UserAccount : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public DateTime? LastLogin { get; set; }
    }
}
