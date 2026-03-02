using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartCampus.AuthService.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartCampus.AuthService.Services
{
    // On définit une interface pour faciliter l'injection de dépendances et les futurs tests unitaires
    public interface IJwtTokenService
    {
        string GenerateToken(UserAccount user, IList<string> roles);
    }

    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        // Injection de IConfiguration pour aller lire notre appsettings.json
        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(UserAccount user, IList<string> roles)
        {
            // 1. Récupération des paramètres depuis appsettings.json
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expiryMinutes = double.Parse(jwtSettings["ExpiryMinutes"]);

            // 2. Création de la clé de sécurité symétrique à partir de notre chaîne secrète
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));

            // 3. Spécification de l'algorithme de signature (HMAC SHA256 est le standard actuel)
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 4. Définition des "Claims" (les revendications / informations contenues dans le token)
            // On y met le minimum vital pour ne pas alourdir la taille du token envoyé sur le réseau HTTP
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id), // L'ID unique (Guid)
                new Claim(JwtRegisteredClaimNames.Email, user.Email!), // L'email de l'utilisateur
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Un ID unique pour ce token précis
            };

            // Ajout dynamique des rôles (Admin, Professeur, Etudiant...)
            // C'est ce qui permettra au RBAC (Role-Based Access Control) de fonctionner sur nos autres API !
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // 5. Configuration des métadonnées du token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = credentials
            };

            // 6. Génération et sérialisation finale du token sous forme de chaîne (String)
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}