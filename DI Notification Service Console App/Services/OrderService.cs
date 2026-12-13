using DI_Notification_Service_Console_App.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Services
{
    internal class OrderService : INotificationSender
    {
        public void Send(string message)
        {
            Console.WriteLine($"Order service: {message}");
        }
    }
}
