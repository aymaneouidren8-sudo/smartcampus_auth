namespace NotificationCenter.DTOs
{
    // ==============================================================================
    // LE CONTRAT D'ÉVÉNEMENT (Event DTO)
    //
    // Rôle : Représente la structure du message JSON qui voyagera dans RabbitMQ.
    // C'est grâce à lui qu'on implémente la fameuse "Matrice des événements" 
    // (ex: rapport_generated, note_published...).
    // ==============================================================================
    public class NotificationEventDTO
    {
        // L'identifiant de la règle métier (ex: "account_activated", "note_published")
        public string MessageName { get; set; } = string.Empty;

        // Le destinataire in-app (le Guid ASP.NET Identity, null si on envoie qu'un email à l'admin)
        public string? TargetUserId { get; set; }

        // Le destinataire email (null si on envoie qu'une notif in-app)
        public string? TargetEmail { get; set; }

        // Le fourre-tout flexible. Permet de passer { "ModuleName": "Maths", "Note": "18" }
        // sans avoir à modifier cette classe à chaque nouveau type de notification.
        public Dictionary<string, string> Payload { get; set; } = new();
    }
}