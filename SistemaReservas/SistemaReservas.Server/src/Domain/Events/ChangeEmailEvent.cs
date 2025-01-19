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
            if (userId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(userId), "El ID de usuario no puede ser nulo");
            }
            if (string.IsNullOrWhiteSpace(newEmail))
            {
                throw new ArgumentNullException(nameof(newEmail), "El nuevo email no puede ser nulo o vacío");
            }
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentNullException(nameof(ip), "La dirección IP no puede ser nula");
            }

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
