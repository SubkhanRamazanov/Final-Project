using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class PdfVM
    {
        [Required,NotNull, MaxLength(100)]
        public string Title { get; set; }
       

        [Required,NotNull]
        public IFormFile PdfDoc { get; set; }
    }
}
