using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Events;
namespace SistemaReservas.Server.src.Domain.Events
{
    public class RegisterEvent : DomainEvent
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public string Ip { get; private set; }
        public TipoAutenticacion TipoAutenticacion { get; private set; }
        public DateTime Timestamp { get; private set; }

        public RegisterEvent(Guid userId, string ip, TipoAutenticacion tipoAutenticacion)
        {
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(ip);
            Validator.EnumNotNull<TipoAutenticacion>();
            this.UserId = userId;
            this.Ip = ip;
            this.TipoAutenticacion = tipoAutenticacion;
            this.Timestamp = DateTime.UtcNow;
        }

        public override Dictionary<String, Object> ObtenerInformacion()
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
