namespace SistemaReservas.Server.src.Domain.Entities
{
    public abstract class NotificationChannel
    {
        protected string name { get; set; }
        protected string type { get; set; }
        public abstract void Configure(Dictionary<String, Object> parameters);
        public abstract void Send(Guid receiverUserId, string title, string message);
    }
}
