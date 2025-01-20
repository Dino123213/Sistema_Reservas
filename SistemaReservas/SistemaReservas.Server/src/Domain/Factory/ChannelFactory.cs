using SistemaReservas.Server.src.Domain.Factory.Interfaces;

namespace SistemaReservas.Server.src.Domain.Factory
{
    public class ChannelFactory : IChannelFactory
    {
        public ChannelFactory() { }

        NotificationChannel CreateChannel(string type, Dictionary<string, Object> parameters)
        {
            return new NotificationChannel();
        }
    }
}
