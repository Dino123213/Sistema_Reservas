using SistemaReservas.Server.src.Dominio.Entidades;
using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol;

namespace SistemaReservas.Server.src.Domain.ValueObjects.Roles.UserRol
{
    public class Leader : IRol
    {
        private const string NOMBREROL = "Lider";
        private List<Permiso> permisos;
        private Usuario usuario;
        private int ExtraPermissions;

        public Leader(Usuario Usuario, List<Permiso> Permisos)
        {
            int permissionLocal=0;
            usuario = Usuario;
            permissionLocal = Permisos.Count;
            crearListaPermisos(Permisos);//Rellena la pila de permisos con los permisos extras
            ExtraPermissions = permisos.Count-permissionLocal;
        }
        public string GetName()
        {
            return "Jugador";
        }
        public void Promote()
        {
            System.Console.WriteLine("UsuarioConRangoMaximo");
        }
        public void Degrade()
        {
            while (ExtraPermissions > 0)
            {
                permisos.RemoveAt(permisos.Count-1);// Remueve el ultimo elemento de la lista
                ExtraPermissions--;
            }
            usuario.setRol(new Player(usuario, permisos));
        }
        public void Interact()
        {
    
    }

    private void crearListaPermisos(List<Permiso> toReturn)
        {
            //Creo los permisos Basicos del rol minimo
            Permiso permiso1 = new Permiso("P005", "Permiso a aceptar partido");
            Permiso permiso2 = new Permiso("P006", "Permiso a gestionar equipo");
            //Relleno la pila de permisos iterable
            toReturn.Add(permiso1);
            toReturn.Add(permiso2);
        }

        public List<Permiso> getPermissions()
        {
            return permisos;
        }
    }
}
