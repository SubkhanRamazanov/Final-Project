using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Core.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedDate { get; set; }=DateTime.UtcNow;

    }
}
