

using StatusEngineApi.Application.Composition;
using StatusEngineApi.Application.StatusEngine;
using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Domain.Repositories;

namespace StatusEngineApi.Application.UseCases.Notification
{
    public class CreateNotificationWithHandlerHandler
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly IClaimRepository _claimRepo;
        private readonly IDocumentRepository _documentRepo;
        private readonly IStatusEngine<NotificationComposition, NotificationTransition> _engine;


        public CreateNotificationWithHandlerHandler(
            IStatusEngine<NotificationComposition, NotificationTransition> engine,
            INotificationRepository notificationRepo,
            IClaimRepository claimRepo,
            IDocumentRepository documentRepo)
        {
            _engine = engine;
            _notificationRepo = notificationRepo;
            _claimRepo = claimRepo;
            _documentRepo = documentRepo;

        }

        public async Task<Domain.Entities.Notification> Handle(CreateNotificationCommand cmd)
        {

            var notification = new Domain.Entities.Notification
            {
                Protocolo = cmd.Protocolo,
                DataOcorrencia = cmd.DataOcorrencia,
                Status = NotificationStatus.PreAvisoCriado
            };

            var claim = await _claimRepo.GetByProtocolo(cmd.Protocolo);
            var documents = await _documentRepo.GetByProtocolo(cmd.Protocolo);

            var context = new NotificationComposition
            {
                Notification = notification,
                Claim = claim,
                Documents = documents
            };

            await _engine.ExecuteTransition(
                context,
                NotificationTransition.CriarPreAvisoComposition
            );

            await _notificationRepo.Save(notification);

            return notification;
        }
    }
}
