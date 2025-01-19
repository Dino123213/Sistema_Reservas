using SistemaReservas.Server.src.Application.Helpers;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class FeedbackReceivedEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid FeedbackId { get; private set; } // Con este ID se puede obtener el id del usuario que la envio
        public string Ip { get; private set; }
        public DateTime Timestamp { get; private set; }


        public FeedbackReceivedEvent(Guid feedbackId, string ip)
        {
            Validator.EnsureGuidIsValid(feedbackId, "FeedbackId");
            Validator.EnsureStringIsValid(ip);
            this.FeedbackId = feedbackId;
            this.Ip = ip;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<String, object> ObtenerInformacion()
        {
            return new Dictionary<String, object>
            {
                { "Id", Id },
                { "FeedbackId", FeedbackId },
                { "Ip", Ip },
                { "Timestamp", Timestamp }
            };
        }
    }
}
