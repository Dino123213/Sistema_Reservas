using SistemaReservas.Server.src.Domain.ValueObjects;
using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor;
namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface IRol
    {
        public string GetName();
        public void Promote();
        public void Degrade();
        public void Interact();

        public List<Permiso> getPermissions();
    }
}
