namespace SistemaReservas.Server.src.Domain.Entities
{
    public class Notification : INotifiable
    {
        public string title { get; protected set; }
        public string message { get; protected set; }
        public Guid To { get; protected set; }
        public NotificationChannel channel { get; protected set; }


    }
}
