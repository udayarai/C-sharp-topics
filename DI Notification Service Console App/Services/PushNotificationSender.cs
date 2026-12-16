using DI_Notification_Service_Console_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class PushNotificationSender : INotificationSender
    {
        public string ProviderName => "push";

        //example of a synchronous operation
        public Task Send(string message)
        {
            Console.WriteLine($"Push notification sent: {message}");
            return Task.CompletedTask;
        }
    }
}
