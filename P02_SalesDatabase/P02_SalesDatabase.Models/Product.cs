using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        [MaxLength(50),Unicode]
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int Sales {  get; set; }
        [MaxLength(250)]
        public string Description { get; set; }



    }
}
