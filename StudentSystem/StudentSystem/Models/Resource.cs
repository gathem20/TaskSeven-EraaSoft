using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using System.Text;

namespace StudentSystem.Models
{
    internal class Resource
    {
        [Key]
      public  int resourceId { get; set; }
        [MaxLength(50)]

      public  string name { get; set; }
        [Unicode(false)]
      public  string Url { get; set; }
            

       public StudentSystem.Enum.Enum.ResourceType resourceType { get; set; }
        public int courseId { get; set; }
        public Course Course { get; set; }

    }
}
