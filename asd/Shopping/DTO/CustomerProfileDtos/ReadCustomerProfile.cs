using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shopping.DTO.CustomerProfileDtos
{
    public class ReadCustomerProfile
    {

        public int Id { get; set; }
        public string Address { get; set; }

        public int Age { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
    }
}