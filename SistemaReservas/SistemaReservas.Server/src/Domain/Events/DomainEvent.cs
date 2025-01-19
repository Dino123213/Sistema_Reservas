using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.Events
{
    public abstract class DomainEvent
    {
        public DomainEvent() { } // Chequear si por convencion se debe dejar vacio
        abstract public Dictionary<String, Object> ObtenerInformacion();
    }
}