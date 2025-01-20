using SistemaReservas.Server.src.Application.Helpers;

namespace SistemaReservas.Server.src.Domain.Entities.NotificationChannels
{
    public class EmailNotification : NotificationChannel
    {
        public String Email { get; protected set; }
        public String Subject { get; protected set; }
        public String Body { get; protected set; }
        public EmailNotification(String email, String subject, String body)
        {
            Validator.EnsureStringIsValid(email);
            Validator.EnsureStringIsValid(subject);
            Validator.EnsureStringIsValid(body);
            this.Name = "Email";
            this.Type = Enums.NotificationChannelType.Externo;
            this.Email = email;
            this.Subject = subject;
            this.Body = body;
        }

        public override void Configure(Dictionary<string, object> parameters)
        {
            throw new NotImplementedException();
        }

        public override void Send(Guid receiverUserId, string title, string message)
        {
            throw new NotImplementedException();
        }
    }
}
