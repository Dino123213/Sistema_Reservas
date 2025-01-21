using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Factory.Interfaces;
using SistemaReservas.Server.src.Infrastructure.Channels;

namespace SistemaReservas.Server.src.Domain.Factory
{
    public class ChannelFactory : IChannelFactory
    {
        public ChannelFactory() { }

        public NotificationChannel CreateChannel(NotificationChannelType type, Dictionary<string, Object> parameters)
        {
            return type switch
            {
                type.Email => new EmailNotification(),
                type.System => new SystemNotification(),
                type.Whatsapp -> new WhatsappNotification(),
                _ => throw new ArgumentException("Tipo de canal invalido")
            };
        }
    }
}
