using StatusEngine.Application.StatusEngine;
using StatusEngine.Domain;

namespace StatusEngine.Application.UseCases.Notification
{
    public class CreateNotificationHandler
    {
        private readonly IStatusEngine<Domain.Notification, NotificationTransition> _engine;
        private readonly INotificationRepository _repo;

        public CreateNotificationHandler(
            IStatusEngine<Domain.Notification, NotificationTransition> engine,
            INotificationRepository repo)
        {
            _engine = engine;
            _repo = repo;
        }

        public async Task<Domain.Notification> Handle(CreateNotificationCommand cmd)
        {
            var notification = new Domain.Notification
            {
                Protocolo = cmd.Protocolo,
                DataOcorrencia = cmd.DataOcorrencia,
                Status = NotificationStatus.Criado
            };

            await _engine.ExecuteTransition(
                notification,
                NotificationTransition.Criar
            );

            await _repo.Save(notification);

            return notification;
        }
    }
}
