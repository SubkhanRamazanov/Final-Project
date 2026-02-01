using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Data.DAL
{
    public class SISDbContext:IdentityDbContext<AppUser>
    {
        public SISDbContext(DbContextOptions<SISDbContext> options) : base(options) {}


        public DbSet<Class> Clases { get; set; }
        public DbSet<Continuity> Continuites { get; set; }
       
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Subject> Subjects { get; set; }
       
        public DbSet<SubjectClass> SubjectClasses { get; set; }
        public DbSet<SubjectExam> SubjectExams { get; set; }
        public DbSet<UserClass> UserClasses { get; set; }
        public DbSet<UserExam> UserExams { get; set; }
        public DbSet<UserSubject> UserSubjects { get; set; }
        public DbSet<Lesson> Lesson { get; set; }
        public DbSet<LessonType> LessonType { get; set; }
        public DbSet<Pdf> Pdfs { get; set; }


    }
}
