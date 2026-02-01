using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Core.Entities
{
    public class UserClass:BaseEntity
    {
        public int ClassId { get; set; }
        public Class Class { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

    }
}
