using DI_Notification_Service_Console_App.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class NotificationService
    {
        private readonly INotificationFactory _notificationFactory;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(INotificationFactory notificationFactory, ILogger<NotificationService> logger)
        {
            _notificationFactory = notificationFactory;
            _logger = logger;
        }

        public async Task NotifyUser(string provider, string message)
        {
            var sender = _notificationFactory.GetNotificationSender(provider);
            await sender.Send(message);
        }
    }
}
