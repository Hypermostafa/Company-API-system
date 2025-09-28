using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Shopping.ApplicationDataBaseContext;
using Shopping.DTO.CategoryDto;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Category : ControllerBase
    {
        private readonly AppDbContext _context;

        public Category(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        
        public async Task<IActionResult> CreateCategory(CreateCategory dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = new Models.Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

           

            return Ok(category);
        }
    }
}