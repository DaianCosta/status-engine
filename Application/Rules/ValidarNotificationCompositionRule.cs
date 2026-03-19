using StatusEngineApi.Application.Composition;
using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Application.Rules
{
    public class ValidarNotificationCompositionRule
    : ITransitionRule<NotificationComposition, NotificationTransition>
    {
        public NotificationTransition Transition => NotificationTransition.CriarPreAvisoComposition;

        public Task ValidateAsync(NotificationComposition ctx)
        {
            if (ctx.Claim == null)
                throw new Exception("Claim não encontrado");

            if (ctx.Claim.Status == ClaimStatus.Recusado)
                throw new Exception("Claim já recusado");

            if (ctx.Documents.Any(d => d.Status == DocumentStatus.Rejeitado))
                throw new Exception("Existem documentos rejeitados");

            return Task.CompletedTask;
        }

        public Task ApplyAsync(NotificationComposition ctx)
        {
            ctx.Notification.Status = NotificationStatus.PreAvisoValidado;
            return Task.CompletedTask;
        }
    }
}
