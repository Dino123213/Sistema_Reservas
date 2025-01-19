using SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Entities.BookingStateFolder
{
    public class Available : IBookingState
    {
        public Booking booking {  get; set; }
        public Available(Booking booking)
        {
            this.booking = booking;
        }


        public void Confirm()
        {
            booking.State = new Confirmed(booking);
        }
        public void Cancel()
        {
            System.Console.WriteLine("Ya fui cancelada");
        }
        public void FindingTeam(PTeam team)
        {
            System.Console.WriteLine("Inicia la busqueda de equipo ");
            booking.State = new FindTeam(booking,team);
        }

        public void Overdue()
        {
            DateTime ActualDate = DateTime.Now;
            TimeSpan ActualTime = DateTime.Now.TimeOfDay;
            if (booking.BookingDate < ActualDate || booking.BookingTime < ActualTime)
            {
                booking.State = new OverdueC(booking);
            }
        }
    }
}
