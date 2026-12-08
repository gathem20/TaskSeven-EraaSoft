using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;
using System.Text;

namespace StudentSystem.Models
{
    internal class Course
    {
        [Key]
      public  int courseId { get; set; }
        [MaxLength(80)]
      public  string name { get; set; }

      public  string? description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
      public  decimal price { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }

        public ICollection<Resource> Resources { get; set; }
        public ICollection<Homework> Homeworks { get; set; }

    }
}
