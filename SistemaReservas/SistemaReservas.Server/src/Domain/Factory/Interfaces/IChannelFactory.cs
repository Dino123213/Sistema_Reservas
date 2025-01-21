using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Infrastructure.Channels;

namespace SistemaReservas.Server.src.Domain.Factory.Interfaces
{
    public interface IChannelFactory
    {
        NotificationChannel CreateChannel(NotificationChannelType type, Dictionary<string, Object> parameters);
    }
}
