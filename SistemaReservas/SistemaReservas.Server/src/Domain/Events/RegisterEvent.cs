using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Events;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class RegisterEvent : DomainEvent
    {
        private DateTime timestamp { get; set; }
        private Guid id { get; set; }

        private User usuario { get; set; }

        private string ip { get; set; }
        public RegisterEvent(DateTime timestamp, Guid id, string ip, User usuario)
        {
            this.timestamp = timestamp;
            this.id = id;
            this.ip = ip;
            this.usuario = usuario;
        }
        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "id", id },
                { "ip", ip },
                { "usuario", usuario },
                { "timestamp", timestamp }
            };
        }
    }
}
