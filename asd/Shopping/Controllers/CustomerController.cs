using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shopping.ApplicationDataBaseContext;
using Shopping.DTO;
using Shopping.Models;

namespace Shopping.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]

        public async Task<IActionResult> GetAllCustomers()
        {
            var customer = await _context.Customers.ToListAsync();

            return Ok(customer);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound("User not Found");
            }

            var readCustomer = new ReadCustomer
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber

            };

            return Ok(readCustomer);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomer dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password = dto.Password,

                CustomerProfile = new CustomerProfile
                {
                    Address = dto.CreateCustomerProfile.Address,
                    Age = dto.CreateCustomerProfile.Age
                }
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomerById), new { id = customer.Id }, customer);
        }


        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateCustomer(int id, CreateCustomer createCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound("User not Found");
            }

            customer.Name = createCustomer.Name;
            customer.Email = createCustomer.Email;
            customer.PhoneNumber = createCustomer.PhoneNumber;
            customer.Password = createCustomer.Password;

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteCustomer(int id)

        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound("User not Found");
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }
    }
}