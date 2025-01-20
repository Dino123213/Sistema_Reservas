using SistemaReservas.Server.src.Application.Services.Notification.Interfaces;
namespace SistemaReservas.Server.src.Application.Services.Notification
{
    public class NotificationSendService : ISendService
    {
        protected Dictionary<String, NotificationChannel> _channels { get; private set; }

        public NotificationSendService()
        {
            _channels = new Dictionary<String, NotificationChannel>();
        }

        public void RegisterChannel(string type, NotificationChannel notificationChannel)
        {
            _channels.Add(type, notificationChannel);
        }

        public void Send(Notification notification)
        {
            if (_channels.ContainsKey(notification.Type))
            {
                _channels[notification.Type].Send(notification);
            }
        }

        public NotificationSendStatus GetStatus(Notification notification)
        {
            if (_channels.ContainsKey(notification.Type))
            {
                return _channels[notification.Type].GetStatus(notification);
            }
            return NotificationSendStatus.NotSent;
        }
    }
}
