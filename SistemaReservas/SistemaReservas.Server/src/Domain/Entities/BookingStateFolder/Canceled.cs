using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder
{
    public class Canceled : IBookingState
    {
        public Booking booking { get; set; }
        public Canceled(Booking booking)
        {
            this.booking = booking;
        }

        public void ChangeEstate()
        {

        }

        public void Confirm()
        {
            booking.State = new Confirmed(booking);
        }
        public void Cancel()
        {
            System.Console.WriteLine("Ya fui cancelada");
        }
        public void FindingTeam(Team team)
        {
            System.Console.WriteLine("Inicia la busqueda de equipo ");
            booking.State = new FindTeam(booking);
        }

        public void Overdue()
        {

        }
    }
}

