using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public abstract class NotificationChannel
    {
        public string name {get; set;}
        public abstract NotificationChannelType Type { get; }

        public NotificationChannel(string Name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentNullException(nameof(Name));
            }
            name = Name;
        }

        public abstract void Configure(Dictionary<string, Object> parameters);
        public abstract void Send(Notification notification);
        public abstract bool ValidateConfiguration();
    }
}