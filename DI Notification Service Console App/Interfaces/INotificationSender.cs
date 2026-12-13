using System;
using System.Collections.Generic;
using System.Text;

namespace DI_Notification_Service_Console_App.Interfaces
{
    internal interface INotificationSender
    {
        async Task Send(string message) { }
    }
}
