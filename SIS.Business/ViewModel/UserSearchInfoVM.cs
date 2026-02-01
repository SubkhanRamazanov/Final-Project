using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Business.ViewModel
{
    public class UserSearchInfoVM
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string ImageUrl { get; set; }
        public ICollection<string> Role { get; set; }

    }
}
