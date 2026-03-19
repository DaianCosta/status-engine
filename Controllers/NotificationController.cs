using Microsoft.AspNetCore.Mvc;
using StatusEngine.Application.StatusEngine;
using StatusEngine.Application.UseCases.Notification;
using StatusEngine.Controllers.Dtos;
using StatusEngine.Domain;

namespace StatusEngine.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationController : ControllerBase
    {
        private readonly CreateNotificationHandler _handler;

        public NotificationController(CreateNotificationHandler handler)
        {
            _handler = handler;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateNotificationRequest request)
        {
            var command = new CreateNotificationCommand
            {
                Protocolo = request.Protocolo,
                DataOcorrencia = request.DataOcorrencia
            };

            var result = await _handler.Handle(command);

            return Ok(result);
        }
    }
}
