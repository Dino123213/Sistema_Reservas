using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol;
using SistemaReservas.Server.src.Dominio;

namespace SistemaReservas.Server.src.Domain.Entities
{
    public class User : BaseEntity
    {
        // Propiedades
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool NotificacionesHabilitadas { get; set; }

        public bool Worker = false;
        public List<CanalNotificacion> CanalesNotificacion { get; private set; } = new List<CanalNotificacion>();
        public IRol rol;

        // Constructor
        //Testing
        public User(Guid id, string nombre, string apellido, string email, string telefono)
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

        public void setRol(IRol rol)
        {
            this.rol = rol;
            rol = new Employee(this);
        }

        public void IsWorker()
        {
            Worker = true;
        }

        public void ConfigurarNotificacion(CanalNotificacion canal, bool habilitar)
        {
            if (habilitar)
            {
                if (!CanalesNotificacion.Contains(canal))
                {
                    CanalesNotificacion.Add(canal);
                    Console.WriteLine($"Canal de notificación {canal.Nombre} habilitado para el usuario {Email}.");
                }
            }
            else
            {
                if (CanalesNotificacion.Contains(canal))
                {
                    CanalesNotificacion.Remove(canal);
                    Console.WriteLine($"Canal de notificación {canal.Nombre} deshabilitado para el usuario {Email}.");
                }
            }
        }

        // Método para agregar un rol al usuario
        public void ascender(int ascensos)
        {
            int promotesTot = ascensos;
            while (ascensos > 0)
            {
                rol.Promote();
                Console.WriteLine("Ascendi un puesto");
                ascensos--;
            }
            Console.WriteLine("Cantidad de ascensos totales" + " " + promotesTot);
        }

        public void desgrade(int descensos)
        {
            int descensTot = descensos;

            while (descensos > 0)
            {
                rol.Degrade();
                Console.WriteLine("Descendi un puesto");
                descensos--;
            }
            Console.WriteLine("Cantidad de descensos totales" + " " + descensTot);
        }


    }
}







