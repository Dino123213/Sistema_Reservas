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
            if (Guid.Empty.Equals(userId))
            {
                throw new ArgumentNullException(nameof(userId), "El id del usuario no puede ser nulo");
            }
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentNullException(nameof(ip), "La dirección IP no puede ser nula");
            }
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
