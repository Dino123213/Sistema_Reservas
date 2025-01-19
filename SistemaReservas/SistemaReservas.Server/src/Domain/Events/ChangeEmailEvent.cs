using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangeEmailEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public User User { get; private set; }
        public string Ip { get; private set; }
        public DateTime Timestamp { get; private set; }

        public ChangeEmailEvent(User usuario, string ip)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede ser nulo");
            }
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentNullException(nameof(ip), "La dirección IP no puede ser nula");
            }

            this.User = usuario;
            this.Ip = ip;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "id", Id },
                { "usuario", User },
                { "ip", Ip },
                { "timestamp", Timestamp }
            };
        }
    }
}
