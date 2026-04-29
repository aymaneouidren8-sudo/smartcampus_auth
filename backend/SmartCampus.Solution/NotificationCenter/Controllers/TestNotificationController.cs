using MassTransit;
using Microsoft.AspNetCore.Mvc;
using NotificationCenter.DTOs;

namespace NotificationCenter.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestNotificationController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public TestNotificationController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        // POST: api/testnotification/simulate
        [HttpPost("simulate")]
        public async Task<IActionResult> SimulateEvent([FromBody] NotificationEventDTO evt)
        {
            // On publie l'événement directement sur RabbitMQ depuis Swagger
            await _publishEndpoint.Publish(evt);

            return Ok(new
            {
                Message = "Événement simulé avec succès !",
                Details = $"L'événement '{evt.MessageName}' a été envoyé dans la file d'attente."
            });
        }
    }
}