using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using TOOLKIT_GC_SMART.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace TOOLKIT_GC_SMART
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var dbContext = new AppDbContext();

            var mapperConfig = new MapperConfiguration(
                cfg => cfg.AddProfile<ToolkitMappingProfile>(),
                NullLoggerFactory.Instance
            );
           
            var mapper = mapperConfig.CreateMapper();
            INotificationService notificationService = new NotificationService(dbContext, mapper);
            IUserService userService = new UserService(dbContext, mapper);
            Application.Run(new Form1(notificationService, userService));
        }
    }
}