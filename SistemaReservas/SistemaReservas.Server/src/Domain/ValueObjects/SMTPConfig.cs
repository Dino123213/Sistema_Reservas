using SistemaReservas.Server.src.Application.Helpers;

namespace SistemaReservas.Server.src.Domain.ValueObjects
{
    public class SMTPConfig
    {
        public String Server { get; protected set; }
        public int Port { get; protected set; }
        public String Email { get; protected set; }
        public String Password { get; protected set; }
        public bool Ssl { get; protected set; } = true;

        public SMTPConfig(string server, int port, string email, string password, bool ssl)
        {
            Validator.EnsureStringIsValid(server);
            Validator.EnsureIsPositiveInteger(port, "port");
            Validator.EnsureStringIsValid(email);
            Validator.EnsureStringIsValid(password);
            this.Server = server;
            this.Port = port;
            this.Email = email;
            this.Password = password;
            this.Ssl = ssl;
        }
    }
}
