using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public abstract class NotificationChannel
    {
        private readonly string _name;
        public string Type { get; protected set; }

        public NotificationChannel(string name, string type)
        {
            _name = name;
            Type = type;
        }

        public abstract void Configure(Dictionary<string, Object> parameters);
        public abstract void Send(Notification notification);
        public abstract bool ValidateConfiguration(Dictionary<string, Object> parameters);
    }
}