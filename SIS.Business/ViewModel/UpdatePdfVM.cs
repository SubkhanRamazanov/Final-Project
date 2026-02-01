using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class UpdatePdfVM
    {
        [ MaxLength(100)]
        public string Title { get; set; }


        
        public IFormFile PdfDoc { get; set; }
    }
}
