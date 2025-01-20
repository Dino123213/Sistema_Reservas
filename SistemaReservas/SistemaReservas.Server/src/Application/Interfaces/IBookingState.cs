using SistemaReservas.Server.src.Domain.ValueObjects;

namespace SistemaReservas.Server.src.Application.Interfaces
{
    public interface IBookingState
    {
    
        public void Confirm();
        public void Cancel();
        public void FindingTeam(PTeam team);

        public void Overdue();
    }
}
