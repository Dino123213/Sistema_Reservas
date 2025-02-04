using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.ValueObjects;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol;
using SistemaReservas.Server.src.Infrastructure.Channels;
using SistemaReservas.Server.src.Infrastructure.SMTP;
namespace SistemaReservas.Server.src.Domain.Entities
{
    public class User : BaseEntity
    {
        // Propiedades

        public List<Notification> Notifications { get; private set; } = new List<Notification>();

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public PhoneNumber Phone { get; set; }
        public Sexo Sex{ get; set; }
        public bool NotificacionesHabilitadas { get; set; }

        public bool Worker = false;

        public List<Booking> pendingBooking { get; set; }
        public NotificationService NotificationService { get; private set; }
       
        public IRol rol;

        // Constructor
        //Testing
        public User(Guid id, string nombre, string apellido, ConfigSMTP config, PhoneNumber telefono)
        {
            Id = id;
            Name = nombre;
            LastName = apellido;
   
            Phone = telefono;
            NotificationService = new NotificationService(config,""); // ????? Ver api token whatsapp
            NotificacionesHabilitadas = true; // Por defecto, habilitamos las notificaciones
            rol = new Player(this);
        }

        // Métodos

        public void ReceiveNotification(Notification notification)
        {
            Notifications.Add(notification);
            MostrarNotificacion(notification);
        }

        private void MostrarNotificacion(Notification notification)
        {
            Console.WriteLine($" Notificación para {Name}: {notification.Title} ." + ": {notification.Message}");
        }
        public void IsWorker()
        {
            Worker = true;
        }

        public void ConfigurarNotificacion(NotificationChannel canal, bool habilitar)
        {
            if (habilitar)
            {
                if (!NotificationService.channels.Contains(canal))
                {
                    NotificationService.channels.Add(canal);
                    Console.WriteLine($"Canal de notificación {canal.name} habilitado para el usuario {Email}.");
                }
            }
            else
            {
                if (NotificationService.channels.Remove(canal))
                { 
                    Console.WriteLine($"Canal de notificación {canal.name} deshabilitado para el usuario {Email}.");
                }
            }
        }

        // Método para agregar un rol al usuario
        public void ascender(Booking booking,PTeam team)
        {
            rol.Promote(booking,team);
            Console.WriteLine("Ascendi un puesto/Cree un partido");

            
        }

        public void degrade()
        {
            rol.Degrade();
            System.Console.WriteLine("Fui degradado/Termino el partido o fue abandonado");
        }

        public void Invite(Booking booking)
        {
            pendingBooking.Add(booking);
            System.Console.WriteLine("Me han invitado al equipo");
        }

        public void remove(Booking booking)
        {
            pendingBooking.Remove(booking);
            System.Console.WriteLine("Me han sacado del equipo");
        }
    }
}







