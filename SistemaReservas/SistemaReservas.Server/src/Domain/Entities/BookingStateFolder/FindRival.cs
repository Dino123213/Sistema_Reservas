using SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Domain.Entities.BookingStateFolder
{
    public class FindRival : IBookingState
    {

        public Booking booking { get; set; }
        public PTeam Pteam { get; set; }
        public FindRival(Booking booking, PTeam team)
        {
            this.booking = booking;
            this.Pteam = team;
        }


        public void Confirm()
        {
            if (Pteam.Size == Pteam.team.Count)
            {
                booking.State = new Confirmed(booking);
            }
        }
        public void Cancel()
        {
            Pteam.BreakTeam();
            DateTime ActualDate = DateTime.Now;
            TimeSpan ActualTime = DateTime.Now.TimeOfDay;
            if (booking.BookingDate > ActualDate && booking.BookingTime > ActualTime)
            {
                booking.State = new Available(booking);
            }
            else
            {
                booking.State = new OverdueC(booking);
            }
        }
          
        public void FindingTeam(PTeam Pteam)
        {
            foreach (User user in Pteam.team) {//Si se deja de buscar de rival desistiendo a la idea entonces se rellena todo
                this.Pteam.team.Add(user);
            }
            Pteam.BreakTeam();
            this.Pteam.SearchingRival = false;
            booking.State = new FindTeam(booking,this.Pteam);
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

