using SistemaReservas.Server.src.Application.Services.Notification.Interfaces;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Infrastructure.Channels;
using NotificationEntity = SistemaReservas.Server.src.Domain.Entities.Notification;
namespace SistemaReservas.Server.src.Application.Services.Notification
{
    public class NotificationSendService : ISendService
    {
        protected Dictionary<NotificationChannelType, NotificationChannel> _channels { get; private set; } = new();

        public NotificationSendService()
        {
            _channels = new Dictionary<NotificationChannelType, NotificationChannel>();
        }

        public void RegisterChannel(NotificationChannelType type, NotificationChannel notificationChannel)
        {
            _channels.Add(type, notificationChannel);
        }

        public void Send(NotificationEntity notification)
        {
            if (notification.Channel != null && _channels.ContainsKey(notification.Channel.Type))
            {
                _channels[notification.Channel.Type].Send(notification);
            }
        }

        public NotificationSendStatus GetStatus(NotificationEntity notification)
        {
            if (notification.Channel != null && _channels.ContainsKey(notification.Channel.Type))
            {
                return _channels[notification.Channel.Type].Type switch
                {
                    NotificationChannelType.Email => NotificationSendStatus.Sent,
                    NotificationChannelType => NotificationSendStatus.Sent,
                    NotificationChannelType.Push => NotificationSendStatus.Sent,
                    _ => NotificationSendStatus.Error,
                };
            }
            return NotificationSendStatus.Error;
        }
    }
}
