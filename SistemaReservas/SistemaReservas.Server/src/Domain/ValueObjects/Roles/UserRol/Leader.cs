using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol;
using SistemaReservas.Server.src.Infrastructure.Channels;


namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol
{
    public class Leader : IRol
    {
        private const string NOMBREROL = "Lider";
        private List<Permiso> permisos;
        private User usuario;
        private int ExtraPermissions;
        private Booking booking;
        private PTeam team;
        public Leader(User Usuario, List<Permiso> Permisos, Booking booking, PTeam team)
        {
            int permissionLocal = 0;
            this.team=team; 
            this.booking = booking;
            usuario = Usuario;
            permissionLocal = Permisos.Count;
            crearListaPermisos(Permisos);//Rellena la pila de permisos con los permisos extras
            ExtraPermissions = permisos.Count - permissionLocal;
            this.team = team;
        }
        public string GetName()
        {
            return "Jugador";
        }
        public void Promote(Booking booking, PTeam team)
        {
            System.Console.WriteLine("UsuarioConRangoMaximo");
        }
        public void Degrade()
        {
            while (ExtraPermissions > 0)
            {
                permisos.RemoveAt(permisos.Count-1);// Remueve el ultimo elemento de la lista
                ExtraPermissions--;
            }
            usuario.rol=new Player(usuario, permisos);
        }
        public void Interact()
        {
    
    }

        private void crearListaPermisos(List<Permiso> toReturn)
        {
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("P005", "Permiso a aceptar partido");
            Permiso permiso2 = new Permiso("P006", "Permiso a gestionar equipo");
            //Relleno la pila de permisos iterable
            toReturn.Add(permiso1);
            toReturn.Add(permiso2);
        }

        public List<Permiso> getPermissions()
        {
            return permisos;
        }

        public void sendInvitation(User user)
        {
            if (team.addMember(user))
            {
                NotificationChannel channel = new SystemNotification("Invitaciones de Equipo");
                var invitacion = new TeamInvitationNotification(usuario.Id, user.Id, "Invitación a Equipo",
                    $"{usuario.Name} te ha invitado a su equipo.", channel);
                user.Invite(booking);
                channel.Send(invitacion, user);
            }
        }

        public void addMember(User user)
        {
            if (team.addMember(user))
            {
                sendInvitation(user);
            }
        }

        public void RemoveMember(User user)
        {
            if (team.RemoveMember(user))
            {
                NotificationChannel channel = new SystemNotification("Invitaciones de Equipo");
                var invitacion = new TeamInvitationNotification(usuario.Id, user.Id, "Invitación a Equipo",
                    $"{usuario.Name} te ha removido de su equipo.", channel);
                user.remove(booking);
                channel.Send(invitacion,user);
            }
        }
        
        public void acceptNotification()
        {
            //Patron visitor para respuesta 
        }

        public void denyNotification()
        {
            //Patron visitor para respuesta 
        }
    }
}
