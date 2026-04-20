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
            try
            {
                if (string.IsNullOrWhiteSpace(NotifTextArea.Text))
                {
                    MessageBox.Show("Treść powiadomienia nie może być pusta.");
                    return;
                }

                if (NotifTextArea.Text.Length > 2000)
                {
                    MessageBox.Show("Powiadomienie może miec maksymalnie 2000 znaków");
                    return;
                }

                var activeUsers = _userService.GetAllActiveUsers();

                if (activeUsers == null || !activeUsers.Any())
                {
                    MessageBox.Show("Nie znaleziono aktywnych użytkowników");
                    return;
                }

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
            catch (Exception ex)
            {
                MessageBox.Show($"Wystąpił błąd {ex.Message}");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
