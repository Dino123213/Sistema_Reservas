namespace SistemaReservas.Server.src.Domain.Entities.NotificationChannels
{
    public class WhatsappNotification : NotificationChannel
    {
        public WhatsappNotification()
        {
            this.Name = "Whatsapp";
            this.Type = Enums.NotificationChannelType.Externo;
        }

        public override void Configure(Dictionary<String, Object> parameters)
        {
            throw new NotImplementedException(); // Test
        }

        public override void Send(Guid receiverUserId, string title, string message)
        {
            throw new NotImplementedException();
        }
    }
}
