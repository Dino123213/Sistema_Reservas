using SistemaReservas.Server.src.Application.Helpers;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangeEmailEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserID { get; private set; }
        public string NewEmail { get; private set; }
        public string Ip { get; private set; }
        public DateTime Timestamp { get; private set; }

        public ChangeEmailEvent(Guid userId, string newEmail, string ip)
        {
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(newEmail);
            Validator.EnsureStringIsValid(ip);
            this.UserID = userId;
            this.Ip = ip;
            this.NewEmail = newEmail;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "Id", Id },
                { "UserId", UserID },
                { "Ip", Ip },
                { "NewEmail", NewEmail },
                { "Timestamp", Timestamp }
            };
        }
    }
}
