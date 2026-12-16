using DI_Notification_Service_Console_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class EmailNotificationSender : INotificationSender
    {
        public string ProviderName => "email";
        public async Task Send(string message)
        {
            await Task.Delay(1000);
            Console.WriteLine($"Email sent: {message}");
        }
    }
}

/*
what is the type of EmailNotificationSender is it INotificatoinSender 
 
 */
