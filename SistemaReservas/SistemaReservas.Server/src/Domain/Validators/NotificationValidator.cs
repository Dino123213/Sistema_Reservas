using SistemaReservas.Server.src.Application.Helpers;
using SistemaReservas.Server.src.Domain.Entities;
using SistemaReservas.Server.src.Domain.Interfaces;

namespace SistemaReservas.Server.src.Domain.Validators
{
    public class NotificationValidator : IValidator<Notification>  
    {
        public bool Validate(Notification entity)
        {
            return true;
        }
    }
}
