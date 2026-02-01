using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Core.Entities
{
    public class UserSubject:BaseEntity
    {
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}
