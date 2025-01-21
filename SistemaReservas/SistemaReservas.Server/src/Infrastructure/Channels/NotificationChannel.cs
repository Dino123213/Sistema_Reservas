using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public abstract class NotificationChannel
    {
        private string _name;
        public abstract NotificationChannelType Type { get; }

        public NotificationChannel(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException(nameof(name));
            }
            _name = name;
        }

        public abstract void Configure(Dictionary<string, Object> parameters);
        public abstract void Send(Notification notification);
        public abstract bool ValidateConfiguration();
    }
}