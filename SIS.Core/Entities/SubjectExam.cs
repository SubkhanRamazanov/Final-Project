using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SIS.Core.Entities
{
    public class SubjectExam:BaseEntity
    {
        public Subject Subject { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SubjectId { get; set; }
        public Exam Exam { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ExamId { get; set; } 
    }
}
