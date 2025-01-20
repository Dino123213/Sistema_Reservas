namespace SistemaReservas.Server.src.Application.Services.Notification.Interfaces
{
    public interface ISendService
    {
        void RegisterChannel(string type, NotificationChannel notificationChannel);
        void Send(Notification notification);
        NotificationSendStatus GetStatus(Notification notification);
    }
}
