namespace SistemaReservas.Server.src.Domain.Entities.NotificationChannels
{
    public class SystemNotification : NotificationChannel
    {
        public SystemNotification()
        {
            this.Name = "System";
            this.Type = Enums.NotificationChannelType.Interno;
        }

        public override void Configure(Dictionary<String, Object> parameters)
        {
            // No configuration needed
        }

        public override void Send(Guid receiverUserId, string title, string message)
        {
            throw new NotImplementedException();
        }

    }
}
