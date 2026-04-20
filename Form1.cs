using TOOLKIT_GC_SMART.Models;
using TOOLKIT_GC_SMART.Services;

namespace TOOLKIT_GC_SMART
{
    public partial class Form1 : Form
    {
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;
        public Form1(INotificationService notificationService, IUserService userService)
        {
            InitializeComponent();
            _notificationService = notificationService;
            _userService = userService;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var activeUsers = _userService.GetAllActiveUsers();

            var notifications = activeUsers.Select(user => new NotificationDto
            {
                IdUser = user.Id,
                Date = DateTime.Now,
                Status = 1,
                Text = NotifTextArea.Text,
                Platform = null
            }).ToList();

            _notificationService.CreateNotifications(notifications);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
