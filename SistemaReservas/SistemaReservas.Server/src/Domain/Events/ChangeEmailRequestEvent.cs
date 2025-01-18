using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.Events
{
    public class ChangeEmailRequestEvent : DomainEvent
    {
        private Guid id { get; set; }
        private DateTime timestamp { get; set; }
        private User usuario { get; set; } 
        private string ip { get; set; }

        public ChangeEmailRequestEvent(Guid id, User usuario, string ip, DateTime timestamp)
        {
            this.id = id;
            this.usuario = usuario;
            this.ip = ip;
            this.timestamp = timestamp;
        }
        public override Dictionary<String, Object> ObtenerInformacion()
        {
            return new Dictionary<String, Object>
            {
                { "id", id },
                { "timestamp", timestamp },
                { "usuario", usuario },
                { "ip", ip }
            };
        }
    }
}
