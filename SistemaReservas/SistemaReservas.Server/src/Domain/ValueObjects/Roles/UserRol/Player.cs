using SistemaReservas.Server.src.Domain.Entities;



namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol
{
    public class Player : IRol
    {
        private const int NROL = 1;
        private List<Permiso> permisos;
        private User usuario;

        public Player(User Usuario) //Constructor creacion de cuenta
        {
            usuario = Usuario;
            permisos = crearListaPermisos();
        }

        public Player(User Usuario, List<Permiso> permisos) // Constructor transicion de Lider a Jugador
        {
            usuario = Usuario;
            this.permisos = permisos;
        }
        public string GetName()
        {
            return "Jugador";
        }
        public void Promote(Booking booking, PTeam team)
        {
            usuario.rol=new Leader(usuario, permisos, booking, team);
        }
        public void Degrade()
        {

        }
        public void Interact()
        {

        }
        private List<Permiso> crearListaPermisos()
        {
            List<Permiso> toReturn = new List<Permiso>();
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("P001", "Permiso a reservar");
            Permiso permiso2 = new Permiso("P002", "Permiso a añadirAmigos");
            Permiso permiso3 = new Permiso("P003", "Permiso a chatear");
            Permiso permiso4 = new Permiso("P004", "Permiso a cancelarParticipacion");
            //Relleno la pila de permisos iterable
            toReturn.Add(permiso1);
            toReturn.Add(permiso2);
            toReturn.Add(permiso3);
            toReturn.Add(permiso4);
            return toReturn;
        }

        public List<Permiso> getPermissions()
        {
            return permisos;
        }

        public void acceptNotification(Notification notification)
        {
            //panel.showNotification(notification);
        }

        public void acceptTeamNotification(Notification notification, Booking booking)
        {
            if (notification != null && booking != null)
            {
                if (!booking.isOverdue())
                {
                    booking.onlineGame.Bookingteam.ConfirmMember(usuario);
                    Console.WriteLine("Jugador confirmado");
                }
            }
        }

        public void DenyTeamNotification(Notification notification, Booking booking)
        {
            if (notification != null && booking != null)
            {
                if (!booking.isOverdue())
                {
                    booking.onlineGame.Bookingteam.RemoveMember(usuario);
                    Console.WriteLine("Jugador no disponible");
                }
            }
        }

        public void denyNotification()
        {
            //Patron visitor para respuesta 
        }

        public void sendInvitation(User user)
        {
            //Creo emailNotificacion
            //Creo whatsappNotificacion
            //Creo SystemNotificacion
        }
    
        public void addMember(User user)
        {
            System.Console.WriteLine("No tengo el rango suficiente para hacerlo :(");
        }

        public void RemoveMember(User user)
        {
            System.Console.WriteLine("No tengo el rango suficiente para hacerlo :(");
        }
    }
}
