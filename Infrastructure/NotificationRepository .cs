using StatusEngine.Domain;

namespace StatusEngine.Infrastructure
{
    public class NotificationRepository : INotificationRepository
    {
        private static readonly List<Notification> _db = new();

        public Task Save(Notification notification)
        {
            _db.Add(notification);
            return Task.CompletedTask;
        }
    }
}
