using TOOLKIT_GC_SMART.Models;
using TOOLKIT_GC_SMART.Services;

namespace TOOLKIT_GC_SMART
{
    public partial class Form1 : Form
    {
        private readonly INotificationService _notificationService;
        public Form1(INotificationService notificationService)
        {
            InitializeComponent();
            _notificationService = notificationService;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NotificationDto notification1 = new NotificationDto();
            notification1.IdUser = 702;
            notification1.Date = DateTime.Now;
            notification1.Status = 1;
            notification1.Text = "test";
            _notificationService.CreateNotification(notification1);
        }
    }
}
