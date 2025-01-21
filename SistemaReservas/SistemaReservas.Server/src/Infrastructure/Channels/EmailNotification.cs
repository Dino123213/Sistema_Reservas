using SistemaReservas.Server.src.Infrastructure.SMTP;
using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class EmailNotification : NotificationChannel
    {
        private ConfigSMTP _smtpConfig;

        public EmailNotification(string name, ConfigSMTP configSMTP) : base(name, "Externo")
        {
            _smtpConfig = configSMTP;
        }

        public void ConfigureSMTP(ConfigSMTP configSMTP)
        {
            _smtpConfig = configSMTP;
        }

        public override void Send(Notification notification)
        {
            // Send email
            if (_smtpConfig == null)
            {
                throw new Exception("SMTP configuration not found");
            }

            if (!_smtpConfig.ValidateConfig())
            {
                throw new Exception("SMTP configuration not valid");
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

        public override void Configure(Dictionary<string, object> parameters)
        {
            // Implementation for configuring the email notification
        }

        public override bool ValidateConfiguration(Dictionary<string, object> parameters)
        {
            return _smtpConfig != null && _smtpConfig.ValidateConfig();
        }
    }
}
