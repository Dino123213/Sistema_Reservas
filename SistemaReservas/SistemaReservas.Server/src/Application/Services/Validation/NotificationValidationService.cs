using SistemaReservas.Server.src.Domain.Interfaces;
using NotificationEntity = SistemaReservas.Server.src.Domain.Entities.Notification;

namespace SistemaReservas.Server.src.Application.Services.Validation
{
    public class NotificationValidationService : ValidationService<NotificationEntity>
    {
        public NotificationValidationService(IValidator<NotificationEntity> validator) : base(validator) { }
    }
}
