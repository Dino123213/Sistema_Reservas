using SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Application.Interfaces;

namespace SistemaReservas.Server.src.Domain.Entities.BookingStateFolder
{
    public class FindTeam : BookingState
    {   
        public Booking booking { get; set; }   
        public FindTeam(Booking booking) {
            this.booking = booking;
        }
        public void ChangeEstate()
        {

        }

        public void Confirm()
        {

        }
        public void Cancel()
        {
            
            System.Console.WriteLine("Se ha cumplido la cantidad de tiempo maximo de busqueda de equipo");
        }
        public void FindingTeam()
        {

        }

        public void Overdue()
        {
            System.Console.WriteLine("Se ha cumplido la cantidad de tiempo maximo de busqueda de equipo");
            booking.State = new Available(booking);
        }
    }
}
