using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace SIS.Core.Entities
{
    public class AppUser:IdentityUser
    {
        [Required,MaxLength(100)]
        public string FullName { get; set; }
        [Required, MaxLength(100)]
        public string Surname { get; set; }
       
        public bool IsStaus { get; set; } = true;
        [ MaxLength(100)]
        public string FatherName { get; set; }

        public string ImageUrl { get; set; }
        [NotMapped, Required]
        public IFormFile Photo { get; set; }
        public ICollection<UserExam> UserExams { get; set; }

        public ICollection<UserClass> UserClasses { get; set; }
        public ICollection<Lesson> Lessons { get; set; }
        public ICollection<UserSubject> UserSubjects { get; set; }

    }
}
