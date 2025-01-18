namespace SistemaReservas.Server.src.Domain.Events
{
    public class CreatedEvent : DomainEvent
    {
        private DateTime timestamp { get; set; }
        private Guid id { get; set; }

        public CreatedEvent(DateTime timestamp, Guid id)
        {
            this.timestamp = timestamp;
            this.id = id;
        }
        public override Dictionary<string, object> ObtenerInformacion()
        {
            return new Dictionary<string, object>
            {
                { "timestamp", timestamp },
                { "id", id }
            };
        }
    }
}
