using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Enums;

namespace SistemaReservas.Server.src.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public Guid ReceiverUserId { get; protected set; }
        public string Title { get; protected set; }
        public string Message { get; protected set; }
        public NotificationChannel Channel { get; protected set; }

        public Notification(Guid receiverUserId, string title, string message, NotificationChannel channel, PrioridadNotificacion priority)
        {
            Validator.EnsureGuidIsValid(receiverUserId, "receiverUserId");
            Validator.EnsureStringIsValid(title);
            Validator.EnsureStringIsValid(message);
            Validator.EnsureEnumIsValidAndNotNull<NotificationChannel>(channel, nameof(channel));
            Validator.EnsureEnumIsValidAndNotNull<PrioridadNotificacion>(priority, nameof(priority));
            this.ReceiverUserId = receiverUserId;
            this.Title = title;
            this.Message = message;
            this.Channel = channel;
        }

        public void SendNotification(Guid receiverUserId, string title, string message)
        {
            Channel.Send(receiverUserId, title, message);
        }
    }
}
