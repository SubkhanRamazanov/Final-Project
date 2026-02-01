using System;
using System.Collections.Generic;
using System.Text;

namespace SIS.Core.Entities
{
    public class Continuity:BaseEntity
    {
      
       public DateTime Date { get; set; }
       public bool IsAttend { get; set; }    
      
    }
}
