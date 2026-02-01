using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Core.Entities
{
    public class Class:BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }

        public ICollection<SubjectClass> SubjectClasses { get; set; }
      public ICollection<UserClass> UserClasses { get; set; }
        public ICollection<Pdf> Pdfs { get; set; }

    }
}
