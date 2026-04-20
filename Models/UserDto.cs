using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TOOLKIT_GC_SMART.Models
{
    public class UserDto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }
}
