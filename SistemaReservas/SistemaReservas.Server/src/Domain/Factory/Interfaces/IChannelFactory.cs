namespace SistemaReservas.Server.src.Domain.Factory.Interfaces
{
    public interface IChannelFactory
    {
        NotificationChannel CreateChannel(string type, Dictionary<string, Object> parameters);
    }
}
