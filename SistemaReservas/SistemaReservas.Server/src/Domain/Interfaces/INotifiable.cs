namespace SistemaReservas.Server.src.Domain.Interfaces
{
    public interface INotifiable
    {
        void SendNotification(Guid userIdReceiver, string title, string message);
    }
}
