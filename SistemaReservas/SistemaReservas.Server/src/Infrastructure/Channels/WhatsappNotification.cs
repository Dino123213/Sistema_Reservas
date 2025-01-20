using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class WhatsappNotification : NotificationChannel
    {
        private readonly string _apiToken;
        public WhatsappNotification (string name, string apiToken) : base(name, "Externo")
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
        }

        public override bool ValidateConfiguration(Dictionary<string, Object> parameters)
        {
            return !string.IsNullOrEmpty(_apiToken);
        }
    }
}
