using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public User Customer { get; set; }
        public Service Service { get; set; }
        public IBookingState State { get; set; }
        public DateTime FechaReserva { get; set; }

        public Booking(User customer, Service service, IBookingState state, DateTime fechaReserva)
        {
            Customer = customer;
            Service = service;
            FechaReserva = fechaReserva;
            State = new Available(this);
        }

        public void Confirm()
        {
            State.Confirm();
        }

        public void FindTeam(Team team)
        {
            State.FindingTeam();
        }

        public void FindRival(Team team )
        {
            State.FindingTeam(team);
        }

        public void Cancel()
        {
            State.Cancel();
        }
        
    }
}

