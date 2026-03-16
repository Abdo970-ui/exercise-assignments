using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace P01_StudentSystem.P01__StudentSystem.Models
{
    internal class Resource
    {
        public ICollection<Resource> Resources { get; set; }
        public int ResourceId { get; set; }
        [MaxLength(50),Unicode]
        public string Name { get; set; }

        public string Url { get; set; }

        public enum ResourceType
        {
            Video,
            Presentation,
            Document,
            Other

        }

        public int CourseId { get; set; }





    }
}
