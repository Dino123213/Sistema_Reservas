using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Enums;

namespace SistemaReservas.Server.src.Domain.Events
{
    public class SentNotificationEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid MessageId { get; private set; } // Con este ID se puede obtener el usuario al que se le fue enviada la notificacion
        public string Ip { get; private set; }
        public DateTime Timestamp { get; private set; }
        public NotificationChannelType TipoCanalNotificacion { get; private set; }

        public SentNotificationEvent(Guid messageId, string ip, NotificationChannelType tipoCanalNotificacion)
        {
            Validator.EnsureGuidIsValid(messageId, "MessageId");
            Validator.EnsureStringIsValid(ip);
            Validator.EnumNotNull<NotificationChannelType>();
            this.MessageId = messageId;
            this.Ip = ip;
            this.TipoCanalNotificacion = tipoCanalNotificacion;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<String, Object> ObtenerInformacion()
        {
            return new Dictionary<String, Object>
            {
                { "Id", Id },
                { "MessageId", MessageId },
                { "Ip", Ip },
                { "TipoCanalNotificacion", TipoCanalNotificacion },
                { "Timestamp", Timestamp }
            };
        }
    }
}
