using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Shopping.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Price { get; set; }

        public List<Order> Orders { get; set; }

        public Category Category { get; set; }

        [ForeignKey("CategoryId")]
        public int CategoryId { get; set; }

    }
}