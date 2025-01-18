using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class FailedLoginEvent : DomainEvent
    {
        private Guid id { get; set; }
        private User usuario { get; set; } // Usuario al que se intento acceder sin suceso
        private string ip { get; set; }
        private DateTime timestamp { get; set; }

        public FailedLoginEvent(Guid id, User usuario, string ip, DateTime timestamp)
        {
            this.id = id;
            this.usuario = usuario;
            this.ip = ip;
            this.timestamp = timestamp;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "id", id },
                { "usuario", usuario },
                { "ip", ip },
                { "timestamp", timestamp }
            };
        }
    }
}
