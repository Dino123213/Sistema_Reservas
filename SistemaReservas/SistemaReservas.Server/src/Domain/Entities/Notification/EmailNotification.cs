using SistemaReservas.Server.src.Application.Helpers;

namespace SistemaReservas.Server.src.Domain.Entities.Notification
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
            this.name = "Email";
            this.type = "Externo";
            this.Email = email;
            this.Subject = subject;
            this.Body = body;
        }

        public override Configure(Dictionary<String, Object> parameters)
        {
            Validator.EnsureDictionaryIsValid(parameters);
            //
        }
    }
}
