using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Core.Entities
{
    public class Exam:BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        public List<UserExam> UserExams{ get; set; }
        public ICollection<SubjectExam> SubjectExams { get; set; }  
    }
}
