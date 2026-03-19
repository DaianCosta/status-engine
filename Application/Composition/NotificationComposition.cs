using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Application.Composition
{
    public class NotificationComposition
    {
        public Notification Notification { get; set; }
        public Claim Claim { get; set; }
        public List<Document> Documents { get; set; }
    }
}
