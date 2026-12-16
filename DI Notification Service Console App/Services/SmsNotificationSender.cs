using DI_Notification_Service_Console_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class SmsNotificationSender : INotificationSender
    {
        public string ProviderName => "sms"; //set the property to match the contract
        public async Task Send(string message)
        {
            await Task.Delay(1000);
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}
