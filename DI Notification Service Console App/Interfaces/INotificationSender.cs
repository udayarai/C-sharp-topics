using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Interfaces
{
    internal interface INotificationSender
    {
        Task Send(string message);
    }
}
