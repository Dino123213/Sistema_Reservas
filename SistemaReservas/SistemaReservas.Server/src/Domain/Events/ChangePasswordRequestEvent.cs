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
            if (Guid.Empty.Equals(userId))
            {
                throw new ArgumentNullException(nameof(userId), "El usuario no puede ser nulo");
            }

            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentException(nameof(ip), "La dirección IP no puede ser nula o vacía");
            }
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
