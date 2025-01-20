using SistemaReservas.Server.src.Application.Services.Notification.Interfaces;
using SistemaReservas.Server.src.Application.Services.Validation;
using SistemaReservas.Server.src.Domain.Entities;
namespace SistemaReservas.Server.src.Application.Services
{
    public class NotificationManager
    {
        private readonly ISendService _sendService;
        private readonly NotificationValidationService _notificationValidationService;
        private readonly IFactoryChannel _factoryChannel;
        public NotificationManager(ISendService sendService, NotificationValidationService notificationValidationService, IFactoryChannel factoryChannel)
        {
            if (sendService == null)
            {
                throw new ArgumentNullException(nameof(sendService));
            }
            if (notificationValidationService == null)
            {
                throw new ArgumentNullException(nameof(notificationValidationService));
            }
            if (factoryChannel == null)
            {
                throw new ArgumentNullException(nameof(factoryChannel));
            }
            _sendService = sendService;
            _notificationValidationService = notificationValidationService;
            _factoryChannel = factoryChannel;
        }
        public void SendNotification(Notification notification)
        {
            if (_notificationValidationService.Validate(notification))
            {
                _sendService.Send(notification);
            }
        }
    }
}
