using SistemaReservas.Server.src.Dominio;

namespace SistemaReservas.Server.src.Domain.Entities
{
    public class Service : BaseEntity
    {
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public float PrecioBase { get; set; }
        public String PoliticaCancelacion { get; set; }

    }
}
