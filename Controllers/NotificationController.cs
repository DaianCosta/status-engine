using Microsoft.AspNetCore.Mvc;
using StatusEngine.Controllers.Dtos;
using StatusEngineApi.Application.UseCases.Notification;


namespace StatusEngineApi.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationController : ControllerBase
    {
        private readonly CreateNotificationHandler _handler;
        private readonly CreateNotificationWithHandlerHandler _handlerWithContext;

        public NotificationController(CreateNotificationHandler handler,
            CreateNotificationWithHandlerHandler handlerWithContext)
        {
            _handler = handler;
            _handlerWithContext = handlerWithContext;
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

        [HttpPost("with-context")]
        public async Task<IActionResult> CreateWithContext(CreateNotificationRequest request)
        {
            var command = new CreateNotificationCommand
            {
                Protocolo = request.Protocolo,
                DataOcorrencia = request.DataOcorrencia
            };

            var result = await _handlerWithContext.Handle(command);

            return Ok(result);
        }
    }
}
