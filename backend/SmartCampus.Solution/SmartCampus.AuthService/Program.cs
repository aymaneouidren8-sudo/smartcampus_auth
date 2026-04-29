using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartCampus.AuthService.data;
using SmartCampus.AuthService.Models;
using SmartCampus.AuthService.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// On récupère la chaîne de connexion définie dans appsettings.json ou via les variables d'environnement (Docker).
// C'est une bonne pratique de sécurité de ne pas la hardcoder ici.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Erreur critique : La chaîne de connexion 'DefaultConnection' est introuvable.");

// Injection du AuthDbContext dans le conteneur de dépendances (IoC).
// On spécifie l'utilisation de SQL Server comme moteur de base de données relationnelle.
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(connectionString));

// On enregistre Identity avec notre modèle personnalisé (UserAccount) et le système de rôles par défaut (IdentityRole).
builder.Services.AddIdentity<UserAccount, IdentityRole>(options =>
{
    // Configuration des stratégies de mot de passe (sécurité stricte pour le campus)
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;

    // Verrouillage du compte après plusieurs échecs (protection contre le brute-force)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Unicité de l'email indispensable pour éviter les doublons d'étudiants/profs
    options.User.RequireUniqueEmail = true;
})
// On indique à Identity d'utiliser notre DbContext (Entity Framework) pour stocker les données
.AddEntityFrameworkStores<AuthDbContext>()
// Ajout des fournisseurs de tokens par défaut (utile plus tard pour le reset de mot de passe ou la confirmation d'email)
.AddDefaultTokenProviders();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// On configure le système d'authentification par JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!))
    };
});

// Configuration du CORS pour autoriser notre application React à communiquer avec l'API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Le port par défaut de Vite/React
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:HostName"] ?? "localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors("AllowReactFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


// Migration automatique au démarrage
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    // Ceci va créer la base ET les tables AspNetUsers si elles n'existent pas
    dbContext.Database.Migrate();
}

app.Run();
