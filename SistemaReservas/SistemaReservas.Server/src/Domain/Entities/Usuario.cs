using SistemaReservas.Server.src.Dominio.Interfaces;
using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor.Roles;

namespace SistemaReservas.Server.src.Dominio.Entidades
{
    public class Usuario : EntidadBase, IAutenticable
    {
        // Propiedades
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public bool NotificacionesHabilitadas { get; set; }
        public List<CanalNotificacion> CanalesNotificacion { get; private set; } = new List<CanalNotificacion>();
        public Rol rol;

        // Constructor
        public Usuario(string nombre, string apellido, string email, string telefono)
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            Telefono = telefono;
            NotificacionesHabilitadas = true; // Por defecto, habilitamos las notificaciones
            rol = new Jugador(this);
        }

        // Métodos

        public void setRol(Rol rol)
        {
            this.rol = rol;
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
            while (ascensos > 0)
            {
                rol.Ascender();
                ascensos--;
            }
        }

        public void desgradar(int descensos)
        {
            while (descensos > 0)
            {
                rol.Degradar();
                descensos--;
            }
        }


    }
}







