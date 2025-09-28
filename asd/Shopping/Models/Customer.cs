using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Shopping.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }


        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Password { get; set; }


        public CustomerProfile CustomerProfile { get; set; }  

        public List<Order> Orders { get; set; }


    }
}