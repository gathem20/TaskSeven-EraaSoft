using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StudentSystem.Models
{
    internal class Student
    {
        [Key]
      public  int studentId { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string name { get; set; }
        [Column(TypeName = "nvarchar(10)")]
        public string? phoneNumber { get; set; }
        public DateTime registrationDate { get; set; }
        public DateTime? birthday { get; set; }
        public ICollection<Homework> Homeworks { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }

    }
}
