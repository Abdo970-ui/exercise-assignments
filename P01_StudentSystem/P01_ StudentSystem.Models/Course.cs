using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Course
    {
        public ICollection<StudentCourse> StudentsEnrolled { get; set; }
        public int CourseId { get; set; }
        [MaxLength(80),Unicode]
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }


    }
}
