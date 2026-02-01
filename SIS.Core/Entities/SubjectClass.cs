using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Core.Entities
{
    public class SubjectClass : BaseEntity
    {
       
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public int ClassId { get; set; }
        public Class Class { get; set; }
    }
}
