using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Infrastructure.Channels;
using SistemaReservas.Server.src.Infrastructure.SMTP;

public class NotificationService
{
    private List<NotificationChannel> _channels;

    public NotificationService(ConfigSMTP smtpConfig, string whatsappApiToken)
    {
        _channels = new List<NotificationChannel> {
            new SystemNotification("Sistema"),
            new EmailNotification("Correo Electrónico", smtpConfig),
            new WhatsappNotification("WhatsApp", whatsappApiToken)
        };
    }

    public void SendNotification(User toUser, string title, string message)
    {
        foreach (var channel in _channels)
        {
            var notification = new Notification
            {
                Title = title,
                Message = message,
                To = toUser.Id,
                Channel = channel
            };

            try
            {
                channel.Send(notification);
                Console.WriteLine(" Notificación enviada por {channel.GetType().Name} a {toUser.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error al enviar notificación por {channel.GetType().Name}: {ex.Message}");
            }
        }
    }
}