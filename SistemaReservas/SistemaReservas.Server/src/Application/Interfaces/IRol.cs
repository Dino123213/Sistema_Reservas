using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface IRol
    {
        public string GetName();
        public void Promote();
        public void Degrade();
        public void Interactuar();

        public Stack<Permiso> getPermisos();
    }
}
