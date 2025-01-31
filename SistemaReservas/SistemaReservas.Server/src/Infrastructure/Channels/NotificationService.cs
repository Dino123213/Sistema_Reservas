using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Infrastructure.Channels;
using SistemaReservas.Server.src.Infrastructure.SMTP;

public class NotificationService
{
    public List<NotificationChannel> channels { get; set; }

    public NotificationService(ConfigSMTP smtpConfig, string whatsappApiToken)
    {
        channels = new List<NotificationChannel> {
            new SystemNotification("Sistema"),
            new EmailNotification("Correo Electrónico", smtpConfig),
            new WhatsappNotification("WhatsApp", whatsappApiToken)
        };
    }

    public void addChannel(NotificationChannel channel)
    {
        channels.Add(channel);
    }

    public void SendNotification(User toUser, string title, string message)
    {
        foreach (var channel in channels)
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
                Console.WriteLine(" Notificación enviada por "+channel.GetType().Name+" a " +  toUser.Name);
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Error al enviar notificación por " + channel.GetType().Name + " a " + toUser.Name);
            }
        }
    }
}