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
                if (notificationSender.ProviderName == provider)
                {
                    Console.WriteLine(notificationSender.GetType().Name);
                    return notificationSender;
                }
            }
            
            throw new ArgumentException("Invalid provider supplied", nameof(provider));          
        }
    }
}

/*
NotificationFactory
- does not know about EmailNotificationSender
- does not know about SmsNotificationSender
- doesn't depend on class names
- can work with any new implementation of INotificationSender, provided it supplies ProviderName
*/
