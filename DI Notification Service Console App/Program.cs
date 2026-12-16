using DI_Notification_Service_Console_App.Interfaces;
using DI_Notification_Service_Console_App.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DI_Notification_Service_Console_App
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Using .Net DI to manage instances
            var services = new ServiceCollection(); //needs to install dependencyInjection package to use IServiceCollection

            /*
            AddSingleton - one instance during the liftime of the application. Shared among all components that require it (caches,config holders, stateless shared client)
            AddTransient - instance create everytime it is requested and are never shared, temp only (Lightweight, stateless service)
            AddScoped - creates an instance once per scope, which is created on every request to the application (e.g. DbContext EF Core per request unit of work)
            */


            //registering scoped implementations and NotificationService
            services.AddScoped<INotificationSender, EmailNotificationSender>();
            services.AddScoped<INotificationSender, PushNotificationSender>();
            services.AddTransient<INotificationSender, SmsNotificationSender>();  //.NET injects the last registered implementation 
            services.AddScoped<NotificationService>();

            //register factory
            services.AddScoped<INotificationFactory, NotificationFactory>();

            ////manually instantiating 
            //IEnumerable<INotificationSender> notificationSenders = new List<INotificationSender>() { new EmailNotificationSender(), new SmsNotificationSender()};
            //var notificationFactory = new NotificationFactory(notificationSenders);
            //var provider = notificationFactory.GetNotificationSender("email"); //this is the instance

            ////manually registering the service
            //services.AddSingleton<INotificationSender>(provider); //only singleton can be used to register manually instantiated service
            
            //register logging
            services.AddLogging(builder => builder.AddConsole()); //install package manager Microsoft.Extensions.Logging.Console

            //build DI service provider
            var serviceProvider = services.BuildServiceProvider();

            //get service
            var logger = serviceProvider.GetRequiredService<ILogger<NotificationService>>();
            var notificationService = serviceProvider.GetRequiredService<NotificationService>();
            var factory = serviceProvider.GetRequiredService<INotificationFactory>();

            var provider = factory.GetNotificationSender("push");
            await provider.Send("Hello");

            //manually instantiating
            //var sender = new SmsNotificationSender();
            //var service = new NotificationService(sender, logger);
            //await service.NotifyUser("Manual: Your order has been shipped");

            await notificationService.NotifyUser("sms", "This is sms message");


        }
    }
}
