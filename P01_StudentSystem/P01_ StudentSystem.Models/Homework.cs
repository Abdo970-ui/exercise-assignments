using System;
using System.Collections.Generic;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Homework
    {
        public ICollection<Homework> HomeworkSubmissions { get; set; }
        public int Id { get; set; }
        public string Content { get; set; }
        public enum ContentType
        {
            Application,
            Pdf,
            Zip
        }


    }
}
