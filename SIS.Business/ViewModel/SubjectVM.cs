using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class SubjectVM
    {
        [NotNull,MaxLength(100)]
        public string Name { get; set; }
    }
}
