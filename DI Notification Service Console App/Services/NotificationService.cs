using DI_Notification_Service_Console_App.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class NotificationService
    {
        private readonly INotificationSender? _notificationSender;
        private readonly ILogger<NotificationService> _logger;
        public NotificationService(INotificationSender notificationSender, ILogger<NotificationService> logger)
        {
            _notificationSender = notificationSender;
            _logger = logger;
        }

        public async Task NotifyUser(string message)
        {
            await _notificationSender.Send(message);
            _logger.LogInformation("Notification has been sent");
        }
    }
}
