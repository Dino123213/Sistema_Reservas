using SistemaReservas.Server.src.Domain.Enums.BranchOffices;
using SistemaReservas.Server.src.Domain.ValueObjects.Roles.WorkerRol;
namespace SistemaReservas.Server.src.Domain.Entities
{
    class Empleado : User
    {
        public String Name;
        public String LastName;
        public BranchOffice branch;

        public Empleado(Guid id, string nombre, string apellido, string email, string telefono, BranchOffice local)
            : base(id, nombre, apellido, email, telefono)
        {
            IsWorker();
            branch = local;
        }

        public void CrearServicio(Service service)
        {
            // Lógica para crear un servicio reservable
        }

        public void CancelBooking(Booking booking)
        {
            // Lógica para cancelarReserva
        }

        public void ModififyBooking(Booking booking)
        {
            // Lógica para modificar una reserva
        }

        public void BanUser(User user)
        {

        }
        public List<string> GenerarReportes()
        {
            // Lógica para generar reportes
            return new List<string>();
        }

    }
}
