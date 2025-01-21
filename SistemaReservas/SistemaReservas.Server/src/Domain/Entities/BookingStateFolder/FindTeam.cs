using SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Entities.BookingStateFolder
{
    public class FindTeam : IBookingState
    {   
        public Booking booking { get; set; }   
        public PTeam team { get; set; }
        public FindTeam(Booking booking, PTeam team) {
            this.booking = booking;
            this.team = team;
        }


        public void Confirm()
        {
            if (team.Size == team.confirmed.Count)
            {
                booking.State = new Confirmed(booking);
            }
        }
        public void Cancel()
        {
            DateTime ActualDate = DateTime.Now;
            TimeSpan ActualTime = DateTime.Now.TimeOfDay;
            team.BreakTeam();
            if (booking.BookingDate > ActualDate && booking.BookingTime > ActualTime)
            {
                booking.State = new Available(booking);
            }
            else
            {
                booking.State = new OverdueC(booking);
            }
        }
        public void FindingTeam(PTeam team)
        {

        }

        public void Overdue()
        {
            System.Console.WriteLine("Se ha cumplido la cantidad de tiempo maximo de busqueda de equipo");
            booking.State = new Available(booking);
        }
    }
}
