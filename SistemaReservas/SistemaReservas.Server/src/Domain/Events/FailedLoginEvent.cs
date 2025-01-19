using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Application.Helpers;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class FailedLoginEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public string Ip { get; private set; }
        public TipoAutenticacion TipoAutenticacion { get; private set; }
        public DateTime Timestamp { get; private set; }

        public FailedLoginEvent(Guid userId, string ip, TipoAutenticacion tipoAutenticacion)
        {
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(ip);
            Validator.EnumNotNull<TipoAutenticacion>();
            this.UserId = userId;
            this.Ip = ip;
            this.TipoAutenticacion = tipoAutenticacion;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "Id", Id },
                { "UserId", UserId },
                { "Ip", Ip },
                { "TipoAutenticacion", TipoAutenticacion },
                { "Timestamp", Timestamp }
            };
        }
    }
}
