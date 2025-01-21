using SistemaReservas.Server.src.Application.Services.Notification.Interfaces;
using SistemaReservas.Server.src.Application.Services.Validation;
using NotificationEntity = SistemaReservas.Server.src.Domain.Entities.Notification;
using SistemaReservas.Server.src.Domain.Factory.Interfaces;
using SistemaReservas.Server.src.Domain.Enums;
namespace SistemaReservas.Server.src.Application.Services
{
    public class NotificationManager
    {
        private readonly ISendService _sendService;
        private readonly NotificationValidationService _notificationValidationService;
        private readonly IChannelFactory _factoryChannel;
        public NotificationManager(ISendService sendService, NotificationValidationService notificationValidationService, IChannelFactory factoryChannel)
        {
            ArgumentNullException.ThrowIfNull(sendService);
            ArgumentNullException.ThrowIfNull(notificationValidationService);
            ArgumentNullException.ThrowIfNull(factoryChannel);

            _sendService = sendService;
            _notificationValidationService = notificationValidationService;
            _factoryChannel = factoryChannel;
        }

        public void SendNotification(string title, string message, Guid to, NotificationChannelType type)
        {
            var channel = _factoryChannel.CreateChannel(type, new Dictionary<string, object>());
            var notification = new NotificationEntity
            {
                Title = title,
                Message = message,
                To = to,
                Channel = channel
            };
            if (_notificationValidationService.Validate(notification))
            {
                _sendService.Send(notification);
            }
            else
            {
                throw new Exception("Notificacion invalida");
            }
        }
    }
}
