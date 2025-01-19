using SistemaReservas.Server.src.Application.Helpers;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangePasswordRequestEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid UserId { get; private set; }

        public string Ip { get; private set; }

        public DateTime Timestamp { get; private set; }

        public ChangePasswordRequestEvent(Guid userId, string ip)
        {
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(ip);
            this.UserId = userId;
            this.Ip = ip;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "Id", Id },
                { "UserId", UserId },
                { "Ip", Ip },
                { "Timestamp", Timestamp }
            };
        }
    }
}
