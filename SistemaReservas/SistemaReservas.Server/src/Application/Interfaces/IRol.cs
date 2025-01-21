using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface IRol
    {
        public string GetName();
        public void Promote(Booking booking, PTeam team);
        public void Degrade();
        public void Interact();

        public List<Permiso> getPermissions();

        public void acceptNotification();

        public void denyNotification();
    }
}
