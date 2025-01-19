using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Application.Helpers;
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
            Validator.EnsureGuidIsValid(userId, "UserId");
            Validator.EnsureStringIsValid(ip);
            Validator.EnumNotNull<TipoAutenticacion>();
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
