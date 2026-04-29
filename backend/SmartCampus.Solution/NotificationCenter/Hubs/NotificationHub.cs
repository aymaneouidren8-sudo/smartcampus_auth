using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NotificationCenter.Hubs
{
    // [Authorize] // On l'activera quand on branchera l'authentification JWT
    public class NotificationHub : Hub
    {
        // En SignalR .NET 8, on n'a souvent même pas besoin de mettre du code ici
        // si on ne fait que "pousser" du serveur vers le client. 
        // L'infrastructure ASP.NET va mapper automatiquement le "UserId" du JWT 
        // à la connexion WebSocket de l'étudiant ou du prof.

        // React appellera cette méthode juste après la connexion
        public async Task RegisterUser(string userId)
        {
            // On ajoute la connexion WebSocket actuelle à un groupe nommé d'après l'ID de l'utilisateur
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }
    }
}