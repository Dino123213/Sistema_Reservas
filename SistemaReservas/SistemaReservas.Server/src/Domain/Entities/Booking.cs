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
        public DateTime BookingDate { get; set; }

        public TimeSpan BookingTime { get; set; }

        public Boolean ReserveInstantly {  get; set; }

        public Booking(User customer, Service service, IBookingState state, DateTime bookingDate , TimeSpan bookingTime)
        {
            Customer = customer;
            Service = service;
            BookingDate = bookingDate;
            BookingTime = bookingTime;
            State = new Available(this);
        }

        public void Confirm()
        {
            State.Confirm();
        }

        public void FindTeam(PTeam team)
        {
            State.FindingTeam(team);
        }

        public void FindRival(PTeam team )
        {
            State.FindingTeam(team);
        }

        public void Cancel()
        {
            State.Cancel();
        }
        
    }
}

