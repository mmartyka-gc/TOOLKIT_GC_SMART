using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TOOLKIT_GC_SMART.Entities
{
    [Table("User", Schema = "GCS")]
    public class UserEntity : BaseEntity
    {
        [Required]
        public bool IsActive { get; set; }
    }
}
