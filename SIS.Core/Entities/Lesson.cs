using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SIS.Core.Entities
{
    public class Lesson:BaseEntity
    {
       
        [NotNull,MaxLength(100)]
        public string Name { get; set; }

        [Range(0, 100, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int? Point { get; set; }
        public LessonType LessonType { get; set; }
        public int LessonTypeId { get; set; }
        public AppUser AppUser { get; set; }
        public string AppUserId   { get; set; }
        public Subject Subject { get; set; }
        public int SubjectId { get; set; }
        public bool IsPresent { get; set; }=true;

    }
}
