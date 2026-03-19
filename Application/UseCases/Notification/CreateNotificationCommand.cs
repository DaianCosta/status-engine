namespace StatusEngineApi.Application.UseCases.Notification
{
    public class CreateNotificationCommand
    {
        public string Protocolo { get; set; }
        public DateTime DataOcorrencia { get; set; }
    }
}
