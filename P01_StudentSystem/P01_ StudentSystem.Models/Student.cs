using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Student
    {
        public ICollection<StudentCourse> CourseEnrollments { get; set; }
        public int StudentId { get; set; }
        [MaxLength(100),Unicode]
        public string Name { get; set; }
        [MaxLength(10)]
        public string PhoneNumber {  get; set; }
        public DateTime RegisteredOn { get; set; }
        public DateTime Birthday { get; set; }






    }
}
