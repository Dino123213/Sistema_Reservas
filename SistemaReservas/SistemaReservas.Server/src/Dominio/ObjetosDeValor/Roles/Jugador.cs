using SistemaReservas.Server.src.Dominio.Entidades;
using SistemaReservas.Server.src.Dominio.Interfaces;
using System.Xml;
namespace SistemaReservas.Server.src.Dominio.ÒbjetosDeValor.Roles
{
    public class Jugador : Rol
    {
        private const string NOMBREROL = "Jugador";
        private Stack<Permiso> permisos;
        private Usuario Usuario;

        public Jugador(Usuario Usuario)
        {
            this.Usuario = Usuario;
            permisos = crearListaPermisos();
        }

        public Jugador(Usuario usuario, Stack<Permiso> permisos)
        {
            this.Usuario = usuario;
            this.permisos = permisos;
        }
        public string ObtenerNombre()
        {
            return NOMBREROL;
        }
        public void Ascender()
        {
            Usuario.setRol(new Lider());
        }
        public void Degradar(int descensos)
        {
            if (descensos < 0)
            {

            }
        }
        public void Interactuar()
        {

        }

        private Stack<Permiso> crearListaPermisos()
        {
            Stack<Permiso> toReturn = new Stack<Permiso>();
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("P001", "Permiso a reservar");
            Permiso permiso2 = new Permiso("P002", "Permiso a añadirAmigos");
            Permiso permiso3 = new Permiso("P003", "Permiso a chatear");
            Permiso permiso4 = new Permiso("P004", "Permiso a cancelarParticipacion");
            //Relleno la pila de permisos iterable
            toReturn.Push(permiso1);
            toReturn.Push(permiso2);
            toReturn.Push(permiso3);
            toReturn.Push(permiso4);
            return toReturn;
        }

        public Stack<Permiso> getPermisos() { 
            return permisos;    
        }
    }
}
