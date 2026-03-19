using StatusEngineApi.Application.StatusEngine;
using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Domain.Repositories;

namespace StatusEngineApi.Application.UseCases.Notification
{
    public class CreateNotificationHandler
    {
        private readonly IStatusEngine<Domain.Entities.Notification, NotificationTransition> _engine;
        private readonly INotificationRepository _repo;

        public CreateNotificationHandler(
            IStatusEngine<Domain.Entities.Notification, NotificationTransition> engine,
            INotificationRepository repo)
        {
            _engine = engine;
            _repo = repo;
        }

        public async Task<Domain.Entities.Notification> Handle(CreateNotificationCommand cmd)
        {
            var notification = new Domain.Entities.Notification
            {
                Protocolo = cmd.Protocolo,
                DataOcorrencia = cmd.DataOcorrencia,
                Status = NotificationStatus.PreAvisoCriado
            };

            await _engine.ExecuteTransition(
                notification,
                NotificationTransition.CriarPreAviso
            );

            await _repo.Save(notification);

            return notification;
        }
    }
}
