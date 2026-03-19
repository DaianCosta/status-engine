using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Application.Rules
{
    public class CriarNotificationRule
    : ITransitionRule<Notification, NotificationTransition>
    {
        public NotificationTransition Transition => NotificationTransition.CriarPreAviso;

        public Task ValidateAsync(Notification entity)
        {
            if (string.IsNullOrEmpty(entity.Protocolo))
                throw new Exception("Protocolo obrigatório");

            if (entity.DataOcorrencia > DateTime.UtcNow)
                throw new Exception("Data de ocorrência inválida");

            return Task.CompletedTask;
        }

        public Task ApplyAsync(Notification entity)
        {
            entity.Status = NotificationStatus.PreAvisoValidado;
            entity.Id = Guid.NewGuid().ToString();

            return Task.CompletedTask;
        }
    }
}
