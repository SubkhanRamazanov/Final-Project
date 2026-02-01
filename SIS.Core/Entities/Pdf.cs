using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SIS.Core.Entities
{
    public class Pdf:BaseEntity
    {
        [Required, MaxLength(100)]
        public string  Title { get; set; }
        [Required, MaxLength(200)]
        public string UrlPdf { get; set; }

        [Required,NotMapped]
        public IFormFile PdfDoc { get; set; }

        public int ClassId { get; set; }
        public int SubjectId    { get; set; }
        public Subject Subject { get; set; }
        public Class Class  { get; set; }

    }
}
