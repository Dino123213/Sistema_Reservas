using SistemaReservas.Server.src.Domain.Enums;
using SistemaReservas.Server.src.Domain.Factory.Interfaces;
using SistemaReservas.Server.src.Infrastructure.Channels;
using SistemaReservas.Server.src.Infrastructure.SMTP;

namespace SistemaReservas.Server.src.Domain.Factory
{
    public class ChannelFactory : IChannelFactory
    {
        public ChannelFactory() { }

        public NotificationChannel CreateChannel(NotificationChannelType type, Dictionary<string, Object> parameters)
        {
            return type switch
            {
                NotificationChannelType.Email => CreateEmailChannel(parameters),
                NotificationChannelType.System => CreateSystemChannel(parameters),
                NotificationChannelType.Whatsapp => CreateWhatsappChannel(parameters),
                _ => throw new ArgumentException("Tipo de canal invalido")
            };
        }

        private NotificationChannel CreateEmailChannel(Dictionary<string, Object> parameters)
        {
            if (!parameters.TryGetValue("SMTPConfig", out var smtpConfig) || smtpConfig is not ConfigSMTP)
            {
                throw new ArgumentException("SMTPConfig es requerido y debe ser una instancia válida de ConfigSMTP.");
            }

            return new EmailNotification("Email", (ConfigSMTP)smtpConfig);
        }

        private NotificationChannel CreateWhatsappChannel(Dictionary<string, Object> parameters)
        {
            if (!parameters.TryGetValue("ApiToken", out var apiToken) || apiToken is not string)
            {
                throw new ArgumentException("ApiToken es requerido y debe ser una cadena de texto.");
            }
            return new WhatsappNotification("Whatsapp", (string)apiToken);
        }

        private NotificationChannel CreateSystemChannel(Dictionary<string, Object> parameters)
        {
            return new SystemNotification("System");
        }
    }
}
