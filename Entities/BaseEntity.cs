using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TOOLKIT_GC_SMART.Entities
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
