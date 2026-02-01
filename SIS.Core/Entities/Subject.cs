using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Core.Entities
{
    public class Subject:BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } 
        public ICollection<SubjectExam> SubjectExams { get; set; } 
        public ICollection<Lesson> Lessons { get; set; }

        public ICollection<SubjectClass> SubjectClasses { get; set; }
        public ICollection<UserSubject> UserSubjects { get; set; }
        public ICollection<Pdf> Pdfs { get; set; }

    }
}
