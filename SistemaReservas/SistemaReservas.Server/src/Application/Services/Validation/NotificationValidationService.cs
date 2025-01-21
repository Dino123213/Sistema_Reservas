using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Application.Services.Validation.Interfaces;

namespace SistemaReservas.Server.src.Application.Services.Validation
{
    public class NotificationValidationService : ValidationService<Notification>
    {
        public NotificationValidationService(IValidator<Notification> validator) : base(validator)
        {

        }

        public override bool Validate(Notification entity)
        {
            return base.Validate(entity);
        }
    }
}
