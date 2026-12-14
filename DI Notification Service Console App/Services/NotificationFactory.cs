using DI_Notification_Service_Console_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class NotificationFactory : INotificationFactory
    {
        private readonly IEnumerable<INotificationSender> _notificationSenders;
        private readonly INotificationSender _notificationSender;
        
        public NotificationFactory(IEnumerable<INotificationSender> notificationSenders)
        {
            _notificationSenders = notificationSenders;
        }

        public INotificationSender GetNotificationSender(string provider)
        {
            provider = provider.ToLower();
            foreach (INotificationSender notificationSender in _notificationSenders)
            {
                if (provider == "email")
                {
                    Console.WriteLine(notificationSender.GetType());
                    return notificationSender;
                }
            }
            return _notificationSender;
                        
        }
    }
}
