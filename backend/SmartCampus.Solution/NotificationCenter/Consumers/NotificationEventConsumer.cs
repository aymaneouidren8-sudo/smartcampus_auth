using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NotificationCenter.Data;
using NotificationCenter.DTOs;
using NotificationCenter.Hubs;
using NotificationCenter.Models;
using NotificationCenter.Services;

namespace NotificationCenter.Consumers
{
    // ==============================================================================
    // LE CONSOMMATEUR D'ÉVÉNEMENTS (Le Cerveau)
    // Auteur : Aymane OUIDREN
    //
    // Rôle : Lit la queue RabbitMQ, détermine le titre et le contenu du message
    // selon la matrice métier, puis dispatche (BDD, SignalR, Email).
    // ==============================================================================
    public class NotificationEventConsumer : IConsumer<NotificationEventDTO>
    {
        private readonly NotificationDbContext _dbContext;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IEmailService _emailService;
        private readonly ILogger<NotificationEventConsumer> _logger;

        public NotificationEventConsumer(
            NotificationDbContext dbContext,
            IHubContext<NotificationHub> hubContext,
            IEmailService emailService,
            ILogger<NotificationEventConsumer> logger)
        {
            _dbContext = dbContext;
            _hubContext = hubContext;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<NotificationEventDTO> context)
        {
            var evt = context.Message;
            _logger.LogInformation($"📥 Événement reçu : {evt.MessageName}");

            string title = "";
            string content = "";

            // ----------------------------------------------------------------------
            // 1. TRADUCTION DE LA MATRICE MÉTIER (Pattern Matching C#)
            // ----------------------------------------------------------------------
            switch (evt.MessageName)
            {
                // ==================================================================
                // MODULE 1 : AUTHENTIFICATION & SÉCURITÉ
                // ==================================================================
                case "user_registered":
                    title = "Bienvenue sur Smart Campus !";
                    content = "Votre inscription a bien été enregistrée. L'administration validera votre compte sous peu.";

                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var dashUrl = evt.Payload.GetValueOrDefault("DashboardUrl", "http://localhost:5173/login");
                        var htmlBody = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 10px;'>
                            <h2 style='color: #2563eb; text-align: center;'>🎓 Inscription Confirmée</h2>
                            <p>Bonjour {evt.Payload.GetValueOrDefault("FirstName", "")} {evt.Payload.GetValueOrDefault("LastName", "")},</p>
                            <p>Votre compte a bien été créé dans notre système. Nous sommes ravis de vous compter parmi nous !</p>
                            <p><i>Note : Si vous êtes étudiant, certaines fonctionnalités peuvent nécessiter une validation de l'administration.</i></p>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='{dashUrl}' style='background-color: #16a34a; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>Aller sur mon espace</a>
                            </div>
                            <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'/>
                            <p style='font-size: 12px; color: #666; text-align: center;'>L'équipe Smart Campus</p>
                        </div>";

                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "password_reset_requested":
                    title = "Réinitialisation de votre mot de passe";
                    content = "Une demande de réinitialisation de mot de passe a été effectuée.";

                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        string resetLink = evt.Payload.GetValueOrDefault("ResetLink", "#");
                        var htmlBody = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 10px;'>
                            <h2 style='color: #dc2626; text-align: center;'>🔐 Réinitialisation de mot de passe</h2>
                            <p>Bonjour {evt.Payload.GetValueOrDefault("FirstName", "")},</p>
                            <p>Nous avons reçu une demande pour réinitialiser le mot de passe de votre compte Smart Campus.</p>
                            <div style='background-color: #fef2f2; border-left: 4px solid #ef4444; padding: 15px; margin: 20px 0;'>
                                Si vous n'êtes pas à l'origine de cette demande, veuillez ignorer cet email.
                            </div>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='{resetLink}' style='background-color: #2563eb; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>Réinitialiser mon mot de passe</a>
                            </div>
                            <p style='font-size: 12px; color: #666;'>Ce lien expirera par mesure de sécurité.</p>
                        </div>";

                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                // ==================================================================
                // MODULE 2 : SERVICE ÉTUDIANT (Scolarité)
                // ==================================================================
                case "annonce_received":
                    title = $"📢 Annonce : {evt.Payload.GetValueOrDefault("Title", "Nouvelle information")}";
                    content = evt.Payload.GetValueOrDefault("Excerpt", "Consultez le tableau d'affichage pour plus de détails.");
                    break;

                case "inscription_validated":
                    var modVal = evt.Payload.GetValueOrDefault("ModuleName", "votre module");
                    title = "✅ Inscription validée";
                    content = $"Votre inscription au module {modVal} a été approuvée pour ce semestre.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3 style='color: #16a34a;'>Confirmation d'inscription</h3><p>Félicitations, l'administration a validé votre inscription au module <b>{modVal}</b> ({evt.Payload.GetValueOrDefault("Semester", "En cours")}).</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "inscription_rejected":
                    var modRej = evt.Payload.GetValueOrDefault("ModuleName", "votre module");
                    title = "❌ Inscription refusée";
                    content = $"Votre demande pour le module {modRej} a été refusée.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3 style='color: #dc2626;'>Refus d'inscription</h3><p>Votre inscription à <b>{modRej}</b> n'a pas été retenue. Motif : {evt.Payload.GetValueOrDefault("Reason", "Capacité atteinte.")}</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "course_material_added":
                    title = $"📚 Nouveau support en {evt.Payload.GetValueOrDefault("ModuleName", "cours")}";
                    content = $"Un nouveau document '{evt.Payload.GetValueOrDefault("DocumentName", "Support")}' est disponible au téléchargement.";
                    break;

                case "student_schedule_updated":
                    title = "🗓️ Modification Emploi du Temps";
                    content = $"Votre emploi du temps a été mis à jour le {evt.Payload.GetValueOrDefault("DateModified", DateTime.Now.ToString("dd/MM/yyyy"))}. {evt.Payload.GetValueOrDefault("Details", "")}";
                    break;

                case "account_activated":
                    title = "Compte étudiant activé !";
                    content = "L'administration a activé votre accès complet aux services du campus.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var loginUrl = evt.Payload.GetValueOrDefault("LoginUrl", "http://localhost:5173/login");
                        var htmlBody = $"<h3>Accès autorisé</h3><p>L'administration a validé votre profil. <a href='{loginUrl}'>Connectez-vous ici</a>.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "account_deactivated":
                    title = "⚠️ Suspension de compte";
                    content = "Votre compte étudiant a été désactivé.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var contactLink = evt.Payload.GetValueOrDefault("ContactAdminLink", "http://localhost:5173/contact");
                        var htmlBody = $"<h3 style='color: red;'>Compte suspendu</h3><p>Suite à une décision administrative, votre compte est désactivé. <a href='{contactLink}'>Contactez-nous</a>.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, title, htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                // ==================================================================
                // MODULE 3 : SERVICE PROFESSEUR (Notes, Réclamations, Planning)
                // ==================================================================
                case "note_published":
                    title = $"📝 Nouvelle note : {evt.Payload.GetValueOrDefault("ModuleName")}";
                    content = $"Votre note a été publiée par {evt.Payload.GetValueOrDefault("ProfName")}.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3 style='color: #2563eb;'>Nouvelle note disponible</h3><p>Bonjour,</p><p>Une nouvelle note a été saisie pour le module <b>{evt.Payload.GetValueOrDefault("ModuleName")}</b>.</p><p>Connectez-vous à votre espace étudiant pour la consulter.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Une nouvelle note est disponible", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "note_updated":
                    title = $"🔄 Mise à jour de note : {evt.Payload.GetValueOrDefault("ModuleName")}";
                    content = $"Votre note a été modifiée après publication.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3>Modification de note</h3><p>Votre note pour le module <b>{evt.Payload.GetValueOrDefault("ModuleName")}</b> a été mise à jour par l'équipe pédagogique.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Mise à jour de votre note", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "reclamation_received":
                    title = "📥 Nouvelle réclamation";
                    content = $"L'étudiant {evt.Payload.GetValueOrDefault("StudentName")} a soumis une réclamation (Réf: {evt.Payload.GetValueOrDefault("ClaimId")}) pour le module {evt.Payload.GetValueOrDefault("ModuleName")}.";
                    break;

                case "reclamation_processed":
                    title = "✅ Réclamation acceptée";
                    content = $"Votre réclamation pour {evt.Payload.GetValueOrDefault("ModuleName")} a été traitée avec succès.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3 style='color: #16a34a;'>Réclamation traitée</h3><p>Votre réclamation a été acceptée par le professeur.</p><p><b>Message du professeur :</b> <i>\"{evt.Payload.GetValueOrDefault("ProfMessage", "Mise à jour effectuée.")}\"</i></p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Suite donnée à votre réclamation", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "reclamation_rejected":
                    title = "❌ Réclamation rejetée";
                    content = $"Votre réclamation pour {evt.Payload.GetValueOrDefault("ModuleName")} a été refusée.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3 style='color: #dc2626;'>Réclamation rejetée</h3><p>Après étude, votre réclamation n'a pas pu aboutir favorablement.</p><p><b>Motif :</b> {evt.Payload.GetValueOrDefault("Reason", "Non justifié.")}</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Suite donnée à votre réclamation", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "schedule_updated":
                    title = "📅 Emploi du temps modifié";
                    content = $"Le responsable planning a modifié votre emploi du temps (Date: {evt.Payload.GetValueOrDefault("DateModified")}).";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3>Mise à jour planning</h3><p>Un changement a été effectué sur votre emploi du temps concernant le créneau suivant : <b>{evt.Payload.GetValueOrDefault("NewSlot")}</b>.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Modification de votre planning", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "notes_deadline_reminder":
                    title = "⏳ Rappel : Saisie des notes";
                    content = "La date limite de saisie approche.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $@"
                        <div style='border-left: 4px solid #f59e0b; padding: 15px; background-color: #fffbeb;'>
                            <h3 style='color: #d97706; margin-top:0;'>Rappel de saisie des notes</h3>
                            <p>Cher professeur,</p>
                            <p>Nous vous rappelons que la date limite de saisie des notes est fixée au <b>{evt.Payload.GetValueOrDefault("DeadlineDate")}</b>.</p>
                            <p>Modules en attente : <i>{evt.Payload.GetValueOrDefault("MissingModules")}</i></p>
                        </div>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Action requise : Saisie des notes", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                // ==================================================================
                // MODULE 4 : STATISTIQUES (Admin / Resp. Planning)
                // ==================================================================
                case "rapport_generated":
                    title = "📊 Rapport généré";
                    content = "Le rapport demandé est prêt.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<h3>Rapport PDF disponible</h3><p>Le rapport <b>{evt.Payload.GetValueOrDefault("ReportName")}</b> a été généré avec succès.</p><p><a href='{evt.Payload.GetValueOrDefault("DownloadLink", "#")}'>Cliquez ici pour le télécharger</a>.</p>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "Votre rapport PDF est prêt", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                case "export_ready":
                    title = "📥 Export prêt";
                    content = $"Votre export {evt.Payload.GetValueOrDefault("ExportType")} est prêt à être téléchargé.";
                    break;

                case "occupation_threshold_exceeded":
                    title = "⚠️ ALERTE CAPACITÉ CRITIQUE";
                    content = $"Le taux d'occupation de la zone {evt.Payload.GetValueOrDefault("CampusArea")} a atteint {evt.Payload.GetValueOrDefault("CurrentRate")}%.";
                    if (!string.IsNullOrEmpty(evt.TargetEmail))
                    {
                        var htmlBody = $"<div style='background-color: #fee2e2; padding: 20px; border-radius: 5px;'><h2 style='color: #b91c1c;'>Alerte de sur-occupation</h2><p>Le taux d'occupation de <b>{evt.Payload.GetValueOrDefault("CampusArea")}</b> est actuellement à <b>{evt.Payload.GetValueOrDefault("CurrentRate")}%</b>. Des mesures de régulation des flux peuvent être nécessaires.</p></div>";
                        await _emailService.SendEmailAsync(evt.TargetEmail, "URGENT : Seuil d'occupation dépassé", htmlBody);
                        evt.TargetEmail = null;
                    }
                    break;

                // ==================================================================
                // FALLBACK (Sécurité)
                // ==================================================================
                default:
                    title = "Nouvelle notification";
                    content = "Vous avez un nouveau message dans votre espace Smart Campus.";
                    _logger.LogWarning($"⚠️ Événement orphelin capturé : {evt.MessageName}");
                    break;
            }

            // ----------------------------------------------------------------------
            // 2. DISTRIBUTION MULTI-CANAL
            // ----------------------------------------------------------------------

            // A. Si on a un utilisateur ciblé (Notification In-App / Écran)
            if (!string.IsNullOrEmpty(evt.TargetUserId))
            {
                // Sauvegarde en Base de Données (PostgreSQL)
                var notification = new Notification
                {
                    UserId = evt.TargetUserId,
                    MessageName = evt.MessageName,
                    Title = title,
                    Content = content,
                    IsRead = false
                };

                _dbContext.Notifications.Add(notification);
                await _dbContext.SaveChangesAsync();

                // Envoi en Temps Réel via WebSockets (SignalR)
                // Seul l'utilisateur ciblé recevra ce message sur son navigateur
                await _hubContext.Clients.Group(evt.TargetUserId).SendAsync("ReceiveNotification", notification);

                _logger.LogInformation($"🚀 Poussé sur l'écran de {evt.TargetUserId}");
            }

            // B. Si on a un Email ciblé (Notification Asynchrone par mail)
            if (!string.IsNullOrEmpty(evt.TargetEmail))
            {
                // On utilise notre interface pour envoyer le mail
                await _emailService.SendEmailAsync(evt.TargetEmail, title, content);
                _logger.LogInformation($"📧 Email envoyé à {evt.TargetEmail}");
            }
        }
    }
}