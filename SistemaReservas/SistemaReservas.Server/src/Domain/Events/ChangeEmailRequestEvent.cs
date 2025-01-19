using SistemaReservas.Server.src.Application.Helpers;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangeEmailRequestEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public DateTime Timestamp { get; private set; }
        public Guid UserId { get; private set; } 
        public string Ip { get; private set; }

        public ChangeEmailRequestEvent(Guid userId, string ip)
        {
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(ip);
            this.UserId = userId;
            this.Ip = ip;
            this.Timestamp = DateTime.UtcNow;
        }
        public override Dictionary<String, Object> ObtenerInformacion()
        {
            return new Dictionary<String, Object>
            {
                { "Id", Id },
                { "Timestamp", Timestamp },
                { "UserId", UserId },
                { "Ip", Ip }    
            };
        }
    }
}
