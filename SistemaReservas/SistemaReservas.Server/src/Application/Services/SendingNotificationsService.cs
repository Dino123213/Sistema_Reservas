using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;

namespace SistemaReservas.Server.src.Application.Services
{
    public class SendingNotificationsService
    {
        protected readonly Dictionary<String, NotificationChannel> channels;

        public SendingNotificationsService()
        {
            this.channels = new Dictionary<String, NotificationChannel>();
        }

        public void AddChannel(NotificationChannel channel)
        {
            this.channels.Add(channel.Name, channel);
        }

        public void SendNotification(Notification notification)
        {
            notification.SendNotification(notification.ReceiverUserId, notification.Title, notification.Message);
        }

        public EstadoEnvio ObtenerEstado(Notification notification)
        {
            return EstadoEnvio.Enviado;
        }
    }
}
