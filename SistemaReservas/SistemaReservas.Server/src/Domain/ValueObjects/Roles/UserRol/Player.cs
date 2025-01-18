using SistemaReservas.Server.src.Dominio.Entidades;
using SistemaReservas.Server.src.Application.Interfaces;
using System.Xml;
using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor;

namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol
{
    public class Player : IRol
    {
        private const int NROL = 1;
        private List<Permiso> permisos;
        private Usuario usuario;

        public Player(Usuario Usuario) //Constructor creacion de cuenta
        {
            usuario = Usuario;
            permisos = crearListaPermisos();
        }

        public Player(Usuario Usuario, List<Permiso> permisos) // Constructor transicion de Lider a Jugador
        {
            usuario = Usuario;
            this.permisos = permisos;
        }
        public string GetName()
        {
            return "Jugador";
        }
        public void Promote()
        {
            usuario.setRol(new Leader(usuario, permisos));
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
    }
}
