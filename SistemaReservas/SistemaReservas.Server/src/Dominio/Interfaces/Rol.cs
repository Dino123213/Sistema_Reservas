using SistemaReservas.Server.src.Dominio.ÒbjetosDeValor;

namespace SistemaReservas.Server.src.Dominio.Interfaces
{
    public interface Rol
    {
        public string ObtenerNombre();
        public void Ascender();
        public void Degradar();
        public void Interactuar();

        public Stack<Permiso> getPermisos();
    }
}
