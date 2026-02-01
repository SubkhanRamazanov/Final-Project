using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class CreateLessonVM
    {
        public string Name { get; set; }
        public int LessonTypeId { get; set; }
        public List<string> AppUserId { get; set; }
        public bool IsPresent { get; set; }
        public List<int?> Point { get; set; }
    }
}
