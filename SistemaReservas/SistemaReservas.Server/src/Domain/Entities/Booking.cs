using System.Xml.Linq;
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

        public List<PTeam> teams { get; set; }

        public Boolean ReserveInstantly {  get; set; }

        public Chalenge onlineGame { get; set; }

        public int size;

        public Booking(int size,User customer, Service service, IBookingState state, DateTime bookingDate , TimeSpan bookingTime)
        {
            PTeam initTeam = new PTeam("", customer, size);
            this.size = size;
            teams.Add(initTeam);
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

        public void FindTeam(List<User> team)
        {
            PTeam pTeam = new PTeam("FriendlyMatch",Customer, team, size);
            teams.Clear(); //Borramos el equipo creado por suposicion
            teams.Add(pTeam);
            State.FindingTeam(pTeam);
        }

        public void FindRival(List<User> team,String name )
        {
            PTeam pTeam = new PTeam(name, Customer, team ,size);
            teams.Clear(); //Borramos el equipo creado por suposicion
            teams.Add(pTeam);
            onlineGame = new Chalenge(pTeam, this);
            State.FindingTeam(pTeam);
        }

        public void Cancel()
        {
            State.Cancel();
        }

        public Boolean isOverdue()
        {
            DateTime ActualDate = DateTime.Now;
            TimeSpan ActualTime = DateTime.Now.TimeOfDay;
            return BookingDate < ActualDate || BookingTime < ActualTime;
        }
    }
}

