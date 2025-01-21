using SistemaReservas.Server.src.Domain.Enums;
using NotificationEntity = SistemaReservas.Server.src.Domain.Entities.Notification;

namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class SystemNotification : NotificationChannel
    {
        public override NotificationChannelType Type => NotificationChannelType.System;

        public SystemNotification(string name) : base(name)
        {
        }
        public override void Configure(Dictionary<string, object> parameters)
        {
            throw new NotImplementedException();
        }

        public override void Send(NotificationEntity notification)
        {

        }

        public override bool ValidateConfiguration()
        {
            return true;
        }

    }
}
