using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TOOLKIT_GC_SMART.Enumy;

namespace TOOLKIT_GC_SMART.Models
{
    public class CreateNotificationDto
    {
        [Required]
        public int IdUser { get; set;  }

        [Required]
        public NotificationStatus Status { get; set; }

        [MaxLength(2000)]
        public string? Text { get; set; }

        public int Platform {  get; set; }
    }
}
