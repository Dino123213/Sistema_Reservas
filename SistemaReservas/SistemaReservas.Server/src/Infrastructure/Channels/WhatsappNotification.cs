using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class WhatsappNotification : NotificationChannel
    {
        public override NotificationChannelType Type => NotificationChannelType.Whatsapp;
        private readonly string _apiToken;
        public WhatsappNotification (string name, string apiToken) : base(name)
        {
            _apiToken = apiToken;
        }

        public override void Configure(Dictionary<string, Object> parameters)
        {
            throw new NotImplementedException();
        }

        public override void Send(Notification notification)
        {
            throw new NotImplementedException();
            // notification.Status = NotificationSendStatus.Enviado;
        }

        public override bool ValidateConfiguration()
        {
            return !string.IsNullOrEmpty(_apiToken);
        }
    }
}
