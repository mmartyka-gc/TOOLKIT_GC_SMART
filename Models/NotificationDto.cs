using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TOOLKIT_GC_SMART.Entities;

namespace TOOLKIT_GC_SMART.Models
{
    public class NotificationDto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdUser { get; set; }

        [Required]
        public DateTimeOffset Date { get; set; } = DateTimeOffset.Now;

        [Required]
        public int Status { get; set; }

        [MaxLength(2000)]
        public string? Text { get; set; }


        public int? Platform { get; set; }

        [ForeignKey("IdUser")]
        public UserEntity User { get; set; }
    }
}
