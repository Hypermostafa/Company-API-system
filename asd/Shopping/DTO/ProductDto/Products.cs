using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shopping.DTO.ProductDto
{

    public class ProductCreateDto
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int CategoryId { get; set; } 
    
}


public class ProductReadDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public string CategoryName { get; set; }
}

}