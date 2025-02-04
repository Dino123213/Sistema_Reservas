using SistemaReservas.Server.src.Domain.Entities;

namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class Chalenge : BaseEntity
    {
        public PTeam Bookingteam { get; set; }
        public User BookingOwner;
        public List<PTeam> RivalTeams;
        public Booking booking;
        
        public Chalenge(PTeam Bteam, Booking booking)
        {   
            this.booking = booking;
            this.Bookingteam = Bteam;
            BookingOwner = Bteam.Lider;
        }
    
        // Estado : Enum { ABIERTA, EN_PROGRESO, FINALIZADA
    
        public void RegisterEquipo(PTeam rival)
        {
            if (rival.isFull()) {
                RivalTeams.Add(rival);
            }
        }

        public void ConfirmRival(PTeam teamSelected)
        {
            booking.Confirm();
            booking.teams.Add(teamSelected);
            foreach (PTeam pteam in RivalTeams)
            {
                if (pteam.Id != teamSelected.Id)
                {
                    pteam.BreakTeam();
                }
            }
        } 

        public void cancelMatch()
        {
            Bookingteam.BreakTeam();
            foreach(PTeam pteam in RivalTeams){
                pteam.BreakTeam();
            }
            RivalTeams.Clear();
            booking.Cancel();
        }
    }
}
