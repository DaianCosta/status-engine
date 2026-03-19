namespace StatusEngine.Domain
{
    public enum NotificationStatus
    {
        PreAvisoCriado,
        PreAvisoValidado,
        PreAvisoRejeitado
    }

    public enum NotificationTransition
    {
        CriarPreAviso
    }

    public class Notification
    {
        public string Id { get; set; }
        public string Protocolo { get; set; }
        public DateTime DataOcorrencia { get; set; }
        public NotificationStatus Status { get; set; }
    }
}
