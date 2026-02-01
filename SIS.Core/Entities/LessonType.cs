using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Core.Entities
{
    public class LessonType:BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
      
        public ICollection<Lesson> Lesson { get; set; }

    }
}
