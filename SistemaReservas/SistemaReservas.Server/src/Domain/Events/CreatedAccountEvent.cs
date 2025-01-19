using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class CreatedAccountEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public TipoAutenticacion TipoAutenticacion { get; private set; }
        public string Ip { get; private set; }
        public DateTime Timestamp { get; private set; }

        public CreatedAccountEvent(Guid userId, string ip, TipoAutenticacion tipoAutenticacion)
        {
            if (Guid.Empty.Equals(userId))
            {
                throw new ArgumentNullException(nameof(userId), "El usuario no puede ser nulo");
            }
            if (string.IsNullOrWhiteSpace(ip))
            {
                throw new ArgumentNullException(nameof(ip), "La dirección IP no puede ser nula");
            }
            if (tipoAutenticacion == TipoAutenticacion.None)
            {
                throw new ArgumentNullException(nameof(tipoAutenticacion), "El tipo de autenticación no puede ser nulo");
            }
            this.UserId = userId;
            this.TipoAutenticacion = tipoAutenticacion;
            this.Ip = ip;
            this.Timestamp = DateTime.UtcNow;
        }
        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "Id", Id },
                { "UserId", UserId },
                { "TipoAutenticacion", TipoAutenticacion },
                { "Ip", Ip },
                { "Timestamp", Timestamp }
            };
        }
    }
}
