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

  

        public void Confirm()
        {
            System.Console.WriteLine("La reserva ya se encuentra confirmada"+"Fecha"+ " InsertarFecha"+ "  "+ "Hora: "+ " "+ "InsertarHora");
        }
        public void Cancel()
        {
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
        public void FindingTeam(PTeam team)
        {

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

