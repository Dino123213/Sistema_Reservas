using SistemaReservas.Server.src.Dominio.Entidades;
using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.ValueObjects;
using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor;
namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol
{
    public class Employee : IRol
    {
        private const string NOMBREROL = "Empleado"; // Rol Base con permisos Base
        private List<Permiso> permisos;
        private Usuario Usuario;
        private int nroPermisos;

        public Employee(Usuario user)
        {
            this.Usuario = user;
        }
        public string GetName()
        {
            return "Empleado";
        }
        public void Promote()
        {

        }
        public void Degrade()
        {

        }
        public void Interact()
        {
            
        }

        public List<Permiso> getPermissions()
        {
            return permisos;
        }
    }
        private Stack<Permiso> crearListaPermisos()
        {
            Stack<Permiso> toReturn = new Stack<Permiso>();
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("W001", "Permisos basicos trabajador");
            Permiso permiso2 = new Permiso("W002", "Permisos basicos trabajador");
            Permiso permiso3 = new Permiso("W003", "Permisos basicos trabajador");

            //Relleno la pila de permisos iterable
            toReturn.Push(permiso1);
            toReturn.Push(permiso2);
            toReturn.Push(permiso3);

            return toReturn;
        }
    }
}
