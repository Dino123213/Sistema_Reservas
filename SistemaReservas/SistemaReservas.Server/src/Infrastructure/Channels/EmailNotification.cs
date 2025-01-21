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
            if (parameters == null || !parameters.TryGetValue("SMTPConfig", out var smtpConfigObj))
            {
                throw new ArgumentException("SMTPConfig es necesario");
            }

            if (smtpConfigObj is ConfigSMTP smtpConfig)
            {
                ConfigureSMTP(smtpConfig);
            }
            else
            {
                throw new InvalidCastException("SMTPConfig invalido.");
            }
        }

        public override bool ValidateConfiguration()
        {
            return _smtpConfig != null && _smtpConfig.ValidateConfig();
        }

        public override void Send(Notification notification)
        {
            if (!ValidateConfiguration())
            {
                throw new InvalidOperationException("La configuración SMTP no es válida.");
            }

            if (notification == null)
            {
                throw new ArgumentNullException(nameof(notification), "Notification cannot be null.");
            }

            if (notification.To == Guid.Empty)
            {
                throw new ArgumentException("El destinatario no está definido.", nameof(notification.To));
            }
            try
            {
                notification.Status = NotificationSendStatus.Enviado;
            }
            catch
            {
                notification.Status = NotificationSendStatus.Error;
                throw;
            }
        }
    }
}
