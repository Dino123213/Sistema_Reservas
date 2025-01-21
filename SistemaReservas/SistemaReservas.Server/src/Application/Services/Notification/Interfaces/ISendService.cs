using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Infrastructure.Channels;
using NotificationEntity = SistemaReservas.Server.src.Domain.Entities.Notification;
namespace SistemaReservas.Server.src.Application.Services.Notification.Interfaces
{
    public interface ISendService
    {
        void RegisterChannel(NotificationChannelType type, NotificationChannel notificationChannel);
        void Send(NotificationEntity notification);
        NotificationSendStatus GetStatus(NotificationEntity notification);
    }
}
