using SistemaReservas.Server.src.Infrastructure.SMTP;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class EmailNotification : NotificationChannel
    {
        private ConfigSMTP _smtpConfig;

        public override NotificationChannelType Type => NotificationChannelType.Email;

        public EmailNotification(string name, ConfigSMTP configSMTP) : base(name)
        {
            _smtpConfig = configSMTP;
        }

        public void ConfigureSMTP(ConfigSMTP configSMTP)
        {
            _smtpConfig = configSMTP;
        }

        public override void Configure(Dictionary<string, object> parameters)
        {
            // Implementation for configuring the email notification
        }

        public override bool ValidateConfiguration()
        {
            return _smtpConfig != null && _smtpConfig.ValidateConfig();
        }

        public override void Send(Notification notification)
        {
            if (!ValidateConfiguration())
            {
                throw new Exception("Configuracion SMTP invalida");
            }
            if (notification == null)
            {
                throw new Exception("Notification not found");
            }

            if (notification.To == Guid.Empty)
            {
                throw new Exception("Recipient not found");
            }
        }
    }
}
