using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class ClassVM
    {
        [
       Range(1,11),
        NotNull]
        public int ClassNumber { get; set; }

        [RegularExpression(@"[a-z]{1}",
        ErrorMessage = "Characters are not allowed."),
        MaxLength(1),
        NotNull]
        public  string ClassLetter { get; set; }
    }
}
