using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Enums;

namespace SistemaReservas.Server.src.Infrastructure.Channels
{
    public class TeamInvitationNotification : Notification
    {
        public Guid LeaderId { get; set; } // ID del líder que envió la invitación

        public TeamInvitationNotification(Guid fromLeader, Guid toPlayer, string title, string message, NotificationChannel channel)
            : base()
        {
            LeaderId = fromLeader;
            Title = title;
            Message = message;
            To = toPlayer;
            Channel = channel;
            Status = NotificationSendStatus.Pendiente;
        }
    }
}
