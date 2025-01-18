namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface BookingState
    {
    
        public void Confirm();
        public void Cancel();
        public void FindingTeam();

        public void Overdue();
    }
}
