namespace SistemaReservas.Server.src.Domain.Entities.Notification
{
    public class SystemNotification : NotificationChannel
    {
        public SystemNotification()
        {
            this.name = "Sistema";
            this.type = "Local";
        }

        public override void Configure(Dictionary<String, Object> parameters)
        {
            // No configuration needed
        }

        public override void Send(Guid receiverUserId, string title, string message)
        {
            // Send notification to user
        }

    }
}
