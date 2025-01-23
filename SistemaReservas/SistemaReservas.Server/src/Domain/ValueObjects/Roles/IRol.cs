using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol;

namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles
{
    public interface IRol
    {
        public string GetName();
        public void Promote(Booking booking, PTeam team);
        public void Degrade();
        public void Interact();

        public List<Permiso> getPermissions();

        public void sendInvitation(User user);

        public void addMember(User user);
        public void RemoveMember(User user);
        
        public void sendNotification(User user);

        public void acceptNotification();

        public void denyNotification();
    }
}
