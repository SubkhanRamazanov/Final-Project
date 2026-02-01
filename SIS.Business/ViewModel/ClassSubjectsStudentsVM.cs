using SIS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class ClassSubjectsStudentsVM
    {
        public List<Subject> Subjects { get; set; }
        public List<AppUser> Students { get; set; }
        public List<AppUser> Teachers { get; set; }
    }
}
