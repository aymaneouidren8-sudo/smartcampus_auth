using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationCenter.Consumers;
using NotificationCenter.Data;
using NotificationCenter.Hubs;
using NotificationCenter.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de données PostgreSQL
builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Ajout de SignalR (WebSockets)
builder.Services.AddSignalR();

// 3. (Temporaire) Mock du service d'email pour compiler en attendant MailKit
builder.Services.AddScoped<IEmailService, MailKitEmailService>();

// 4. Configuration de MassTransit et RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // On enregistre notre Consumer
    x.AddConsumer<NotificationEventConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        // Connexion au broker (injecté via docker-compose)
        cfg.Host(builder.Configuration["RabbitMQ:HostName"] ?? "localhost", "/", h => {
            h.Username("guest");
            h.Password("guest");
        });

        // Configuration du point de terminaison (Queue)
        cfg.ReceiveEndpoint("smartcampus_notifications_queue", e =>
        {
            // On lie la file d'attente au consommateur
            e.ConfigureConsumer<NotificationEventConsumer>(context);
        });
    });
});

// 5. Configuration CORS (VITAL pour que React puisse se connecter au Hub SignalR)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Obligatoire pour SignalR
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReact");

app.UseAuthorization();

app.MapControllers();

// 6. Mappage du Endpoint SignalR
app.MapHub<NotificationHub>("/ws-notifications");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    dbContext.Database.Migrate();
}


app.Run();