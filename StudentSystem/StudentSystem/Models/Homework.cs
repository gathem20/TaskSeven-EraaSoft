using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentSystem.Models
{
    internal class Homework
    {
        [Key]
      public  int homeworkId { get; set; }
        [Unicode(false)]
      public  string content { get; set; }
        public StudentSystem.Enum.Enum.ContentType contentType { get; set; }
        public DateTime submissionDate { get; set; }
        public int studentId { get; set; }
        public int courseId { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
