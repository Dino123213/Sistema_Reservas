using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangePasswordRequestEvent : DomainEvent
    {
        private Guid Id { get; set; } = Guid.NewGuid();

        private User User { get; set; }

        private string Ip { get; set; }

        private DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public ChangePasswordRequestEvent(User user, string ip)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "El usuario no puede ser nulo");
            }

            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentException(nameof(ip), "La dirección IP no puede ser nula o vacía");
            }
            this.User = user;
            this.Ip = ip;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "id", Id },
                { "user", User },
                { "ip", Ip },
                { "timestamp", Timestamp }
            };
        }
    }
}
