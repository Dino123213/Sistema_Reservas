namespace SistemaReservas.Server.src.Infrastructure.SMTP
{
    public class ConfigSMTP
    {

        public string Server { get; }
        public int Port { get; }
        public string User { get; }
        public string Password { get; }
        public bool UseSSL { get; }
        public ConfigSMTP(string server, int port, string user, string password, bool ssl)
        {
            if (string.IsNullOrEmpty(server)) throw new ArgumentException("El servidor no puede estar vacío.", nameof(server));
            if (port <= 0) throw new ArgumentException("El puerto debe ser mayor a 0.", nameof(port));
            if (string.IsNullOrEmpty(user)) throw new ArgumentException("El usuario no puede estar vacío.", nameof(user));
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("La contraseña no puede estar vacía.", nameof(password));

            Server = server;
            Port = port;
            User = user;
            Password = password;
            UseSSL = ssl;
        }
        public bool ValidateConfig()
        {
            return !string.IsNullOrEmpty(Server) &&
                   Port > 0 &&
                   !string.IsNullOrEmpty(User) &&
                   !string.IsNullOrEmpty(Password);
        }
    }
}
