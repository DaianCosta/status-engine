
using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Domain.Repositories
{
    public interface INotificationRepository
    {
        Task Save(Notification notification);
        Task<Notification> GetByProtocolo(string protocolo);
    }
}
