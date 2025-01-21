using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Interfaces;
using SistemaReservas.Server.src.Infrastructure.Channels;

namespace SistemaReservas.Server.src.Domain.Entities
{
    public class Notification : BaseEntity, INotifiable
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public Guid To { get; set; }
        public NotificationChannel? Channel { get; set; }
        public NotificationSendStatus Status { get; set; } = NotificationSendStatus.Pendiente;

        public void SendNotification(Guid to, string title, string message, NotificationChannel channel)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("El titulo no puede ser null o vacio", nameof(title));
            if (string.IsNullOrEmpty(message))
                throw new ArgumentException("El mensaje no puede ser null o vacio", nameof(message));
            if (channel == null)
                throw new ArgumentNullException(nameof(channel));


            try
            {
                channel.Send(this);
                Status = NotificationSendStatus.Enviado;
            }
            catch
            {
                Status = NotificationSendStatus.Error;
                throw;
            }
        }
    }
}
