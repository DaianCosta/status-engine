

using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Domain.Repositories;

namespace StatusEngineApi.Infrastructure
{
    public class NotificationRepository : INotificationRepository
    {
        private static readonly List<Notification> _db = new();

        public Task<Notification> GetByProtocolo(string protocolo)
        {
            var result = _db.FirstOrDefault(x => x.Protocolo == protocolo);

            return Task.FromResult(result);
        }

        public Task Save(Notification notification)
        {
            _db.Add(notification);
            return Task.CompletedTask;
        }
    }
}
