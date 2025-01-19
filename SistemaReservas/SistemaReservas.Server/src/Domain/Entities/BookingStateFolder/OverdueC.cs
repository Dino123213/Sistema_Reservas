using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder
{
    public class OverdueC : IBookingState
    {
        public Booking booking {  get; set; }
        public OverdueC(Booking booking) { 
            this.booking = booking;
        }

        public void ChangeEstate()
        {
            System.Console.WriteLine("La reserva ha caducado");
        }

        public void Confirm()
        {
            System.Console.WriteLine("La reserva ha caducado");
        }
        public void Cancel()
        {
            System.Console.WriteLine("La reserva ha caducado");
        }
        public void FindingTeam(Team team)
        {
            System.Console.WriteLine("La reserva ha caducado");
        }

        public void Overdue()
        {
            System.Console.WriteLine("La reserva ha caducado");
        }
    }
}

