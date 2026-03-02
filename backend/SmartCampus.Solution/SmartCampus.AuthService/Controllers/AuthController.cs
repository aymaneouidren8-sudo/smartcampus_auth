using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCampus.AuthService.data;
using SmartCampus.AuthService.DTOs;
using SmartCampus.AuthService.Models;
using SmartCampus.AuthService.Services;

namespace SmartCampus.AuthService.Controllers
{
    // Indique que cette classe est un contrôleur d'API et gère les requêtes HTTP
    [ApiController]
    [Route("api/[controller]")] // La route sera /api/auth
    public class AuthController : ControllerBase
    {
        // UserManager gère les opérations sur les utilisateurs (création, vérification MDP)
        private readonly UserManager<UserAccount> _userManager;
        // RoleManager gère les rôles (Admin, Professeur, Etudiant)
        private readonly RoleManager<IdentityRole> _roleManager;
        // Notre service maison pour fabriquer le passeport (JWT)
        private readonly IJwtTokenService _jwtTokenService;

        private readonly AuthDbContext _context;

        // Injection des dépendances via le constructeur
        public AuthController(
            UserManager<UserAccount> userManager,
            RoleManager<IdentityRole> roleManager,
            IJwtTokenService jwtTokenService,
            AuthDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
        }

        // POST: /api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            // 1. Vérifier si l'utilisateur existe déjà pour éviter les doublons
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                // AUDIT : Enregistrement d'une tentative d'inscription échouée
                await LogActionAsync(null, "REGISTER_FAILED", $"Email déjà utilisé: {model.Email}");
                return BadRequest(new { Message = "Un compte avec cet email existe déjà." });
            }

            // 2. Création de l'entité UserAccount
            var user = new UserAccount
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email // Identity utilise UserName par défaut, on met l'email pour simplifier
            };

            // 3. Sauvegarde dans la base de données (Identity va hasher le mot de passe automatiquement)
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                await LogActionAsync(null, "REGISTER_FAILED", $"Échec de création pour {model.Email}. Raison: Mots de passe trop faibles.");
                // Si le mot de passe est trop faible, Identity renverra les erreurs ici
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { Message = "Erreur lors de la création du compte", Errors = errors });
            }

            // 4. Gestion dynamique des rôles (très utile pour notre environnement de développement)
            // Si le rôle demandé (ex: "Etudiant") n'existe pas en BDD, on le crée à la volée
            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                await _roleManager.CreateAsync(new IdentityRole(model.Role));
            }

            // 5. Assignation du rôle à notre nouvel utilisateur
            await _userManager.AddToRoleAsync(user, model.Role);

            // AUDIT : Inscription réussie !
            await LogActionAsync(user.Id, "REGISTER_SUCCESS", $"Nouveau compte créé : {model.Email} Rôle: {model.Role}");

            // Code 201: Created. On renvoie un petit message de succès au front-end
            return StatusCode(StatusCodes.Status201Created, new { Message = "Compte créé avec succès." });
        }

        // POST: /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            // 1. Recherche de l'utilisateur par son email
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // AUDIT : Tentative de connexion avec un email inconnu
                await LogActionAsync(null, "LOGIN_FAILED", $"Tentative avec email inconnu: {model.Email}");
                // Message générique pour des raisons de sécurité (on ne dit pas si c'est l'email ou le mdp qui est faux)
                return Unauthorized(new { Message = "Identifiants invalides." });
            }

            // 2. Vérification du mot de passe
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
            {
                // AUDIT : Mauvais mot de passe
                await LogActionAsync(user.Id, "LOGIN_FAILED", $"Mot de passe incorrect pour : {user.Email}");
                return Unauthorized(new { Message = "Identifiants invalides." });
            }

            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            // AUDIT : Connexion réussie (Point 3)
            await LogActionAsync(user.Id, "LOGIN_SUCCESS", $"Authentification validée pour : {user.Email}");

            // 3. Récupération des rôles de l'utilisateur (il peut en avoir plusieurs)
            var userRoles = await _userManager.GetRolesAsync(user);

            // 4. Génération du JWT via notre service
            var token = _jwtTokenService.GenerateToken(user, userRoles);

            // 5. On retourne le token au format JSON pour que React puisse le stocker (localStorage ou cookie)
            return Ok(new
            {
                Token = token,
                Message = "Connexion réussie.",
                // On peut aussi renvoyer l'email et les rôles pour faciliter la vie du front-end
                Email = user.Email,
                Roles = userRoles,
                LastLogin = user.LastLogin
            });
        }

        // GET: /api/auth/test-admin
        [HttpGet("test-admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult TestAdminRoute()
        {
            // Cette ligne ne sera exécutée que si le JWT est validé
            return Ok(new { Message = "Félicitations ! Vous avez accès à cette zone car vous êtes un Administrateur du Smart Campus." });
        }

        private async Task LogActionAsync(string? userId, string action, string details)
        {
            var log = new SystemLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                Timestamp = DateTime.UtcNow
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        // GET: /api/auth/logs
        [HttpGet("logs")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSystemLogs()
        {
            // On récupère les 50 derniers événements, du plus récent au plus ancien
            var logs = await _context.Logs
                                     .OrderByDescending(l => l.Timestamp)
                                     .Take(50)
                                     .ToListAsync();

            return Ok(logs);
        }
    }
}
