using SistemaReservas.Server.src.Dominio.Entidades;
using SistemaReservas.Server.src.Dominio.Interfaces;

namespace SistemaReservas.Server.src.Dominio.ÒbjetosDeValor.Roles
{
    public class Empleado : Rol
    {
        private const string NOMBREROL = "Empleado";
        private Stack<Permiso> permisos;
        private Usuario Usuario;
        private int nroPermisos;

        public string ObtenerNombre()
        {
            return NOMBREROL;
        }
        public void Ascender()
        {
            Usuario.setRol(new Administrador());

        }
        public void Degradar()
        {
            while (nroPermisos != 0)
            {
                permisos.Pop();
            }
            Usuario.setRol(new Lider(Usuario, permisos));
        }
        public void Interactuar()
        {

        }

        public Stack<Permiso> getPermisos()
        {
            return permisos;
        }

        private Stack<Permiso> crearListaPermisos()
        {
            Stack<Permiso> toReturn = new Stack<Permiso>();
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("P001", "Permiso a reservar");
            Permiso permiso2 = new Permiso("P002", "Permiso a añadirAmigos");
            Permiso permiso3 = new Permiso("P003", "Permiso a chatear");
  
            //Relleno la pila de permisos iterable
            toReturn.Push(permiso1);
            toReturn.Push(permiso2);
            toReturn.Push(permiso3);

            return toReturn;
        }
    }
}
