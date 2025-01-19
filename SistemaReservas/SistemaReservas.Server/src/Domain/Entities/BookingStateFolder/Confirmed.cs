using SistemaReservas.Server.src.Application.Interfaces;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Entities.BookingStateFolder;
using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Domain.Entities.BookingStateFolder
{
    public class Confirmed : IBookingState
    {
        public Booking booking {  get; set; }
        public Confirmed(Booking booking) {
            this.booking = booking;
        }

        public void ChangeEstate()
        {

        }

        public void Confirm()
        {
            System.Console.WriteLine("La reserva ya se encuentra confirmada"+"Fecha"+ " InsertarFecha"+ "  "+ "Hora: "+ " "+ "InsertarHora");
        }
        public void Cancel()
        {
            booking.State = new Canceled(booking);
        }
        public void FindingTeam(Team team)
        {

        }

        public void Overdue()
        {
            booking.State = new OverdueC(booking);
        }
    }
}

