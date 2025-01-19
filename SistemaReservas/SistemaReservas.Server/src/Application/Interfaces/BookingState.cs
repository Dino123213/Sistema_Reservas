namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface IBookingState
    {
    
        public void Confirm();
        public void Cancel();
        public void FindingTeam();

        public void Overdue();
    }
}
