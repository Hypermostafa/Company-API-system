using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shopping.Models;

namespace Shopping.DTO.OrderDto
{
    public class CreateOrder
    {
        
         public List<int> ProductId { get; set; }
    }
}