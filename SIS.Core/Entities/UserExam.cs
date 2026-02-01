using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Core.Entities
{
    public class UserExam:BaseEntity
    {
        public AppUser AppUser { get; set; }
        public Exam Exam { get; set; }
        public string AppUserId { get; set; }
        public int ExamId { get; set; }

        [Range(0, 100)]
        public double Point { get; set; }
    }
}
