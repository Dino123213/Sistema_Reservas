using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol;
namespace SistemaReservas.Server.src.Dominio.Entidades
{
    public class Usuario : EntidadBase
    {
        // Propiedades
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneN { get; set; }
        public bool NotificacionesHabilitadas { get; set; }

        public bool Worker=false;
        public List<CanalNotificacion> CanalesNotificacion { get; private set; } = new List<CanalNotificacion>();
        public IRol rol;

        // Constructor
        public Usuario(string nombre, string apellido, string email, string telefono)
        {
            Name = nombre;
            LastName = apellido;
            Email = email;
            PhoneN = telefono;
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
            int promotesTot=ascensos;
            while (ascensos > 0)
            {
                rol.Promote();
                System.Console.WriteLine("Ascendi un puesto");
                ascensos--;
            }
            System.Console.WriteLine("Cantidad de ascensos totales" + " " + promotesTot); 
        }

        public void desgrade(int descensos)
        {
            int descensTot=descensos;
           
            while (descensos > 0)
            {
                rol.Degrade();
                System.Console.WriteLine("Descendi un puesto");
                descensos--;
            }
            System.Console.WriteLine("Cantidad de descensos totales" + " " + descensTot);
        }


    }
}







