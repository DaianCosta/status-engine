namespace StatusEngine.Domain
{
    public interface INotificationRepository
    {
        Task Save(Notification notification);
    }
}
