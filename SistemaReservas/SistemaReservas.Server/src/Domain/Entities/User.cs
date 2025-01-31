using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.ValueObjects;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol;
using SistemaReservas.Server.src.Infrastructure.Channels;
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
        public List<NotificationChannel> CanalesNotificacion { get; private set; } = new List<NotificationChannel>();
        public IRol rol;

        // Constructor
        //Testing
        public User(Guid id, string nombre, string apellido, string email, PhoneNumber telefono)
        {
            Id = id;
            Name = nombre;
            LastName = apellido;
            Email = email;
            Phone = telefono;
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
                if (!CanalesNotificacion.Contains(canal))
                {
                    CanalesNotificacion.Add(canal);
                    Console.WriteLine($"Canal de notificación {canal.name} habilitado para el usuario {Email}.");
                }
            }
            else
            {
                if (CanalesNotificacion.Contains(canal))
                {
                    CanalesNotificacion.Remove(canal);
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

    }
}







