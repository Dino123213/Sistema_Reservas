namespace SistemaReservas.Server.src.Infrastructure.SMTP
{
    public class ConfigSMTP
    {
        private readonly string _server;
        private readonly int _port;
        private readonly string _user;
        private readonly string _password;
        private readonly bool _ssl;

        public ConfigSMTP(string server, int port, string user, string password, bool ssl)
        {
            _server = server;
            _port = port;
            _user = user;
            _password = password;
            _ssl = ssl;
        }

        public bool ValidateConfiguration()
        {
            return !string.IsNullOrEmpty(_server) && _port > 0 && !string.IsNullOrEmpty(_user) && !string.IsNullOrEmpty(_password);
        }
    }

}
