using SistemaReservas.Server.src.Infrastructure.Channels;

namespace SistemaReservas.Server.src.Domain.Interfaces
{
    public interface INotifiable
    {
        void SendNotification(Guid to, string title, string message, NotificationChannel channel);
    }
}
