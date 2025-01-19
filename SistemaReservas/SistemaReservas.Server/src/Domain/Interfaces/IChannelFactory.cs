using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.Interfaces
{
    public interface IChannelFactory
    {
        NotificationChannel CreateChannel(string type, Dictionary<string, object> parameters);
    }
}
