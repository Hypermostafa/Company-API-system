 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication13.DTO_s.ContractDto;
using WebApplication13.DTO_s.DepartmentDto;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.DTO_s.ProjectDto;
using WebApplication13.Models;
using WebApplication13.Repositorys.Generics;
using WebApplication13.Repositorys.Normal_Repository_s.DepartmentRepo;
using WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo;

namespace WebApplication13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly iEmployeeRepo _employeeRepo;
        private readonly iDepartmentRepo _departmentRepo;

        public EmployeeController(iEmployeeRepo employeeRepo, iDepartmentRepo departmentRepo)
        {
            _employeeRepo = employeeRepo;
            _departmentRepo = departmentRepo;

        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployee dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            var department = await _departmentRepo.GetById(dto.DepartmentId);
            if (department == null)
            {
                return NotFound("Department not found");
            }

  
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                DepartmentId = dto.DepartmentId
            };

    
            await _employeeRepo.Create(employee);
            await _employeeRepo.SaveChanges();

            return Ok(new
            {
                employee.Id,
                employee.Name,
                employee.Email,
                employee.Phone,
                employee.DepartmentId
            });
        }



        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepo.GetAllDetails();

            var result = employees.Select(e => new ReadEmployee
            {
                Id = e.Id,
                Name = e.Name,
                Phone = e.Phone,
                Email = e.Email,

                Department = e.Department == null ? null : new ReadDepartment
                {
                    Id = e.Department.Id,
                    Name = e.Department.Name,
                    Location = e.Department.Location
                },

                Contract = e.Contract == null ? null : new ReadContract
                {
                    Id = e.Contract.Id,
                    StartDate = e.Contract.StartDate,
                    EndDate = e.Contract.EndDate,
                    Salary = e.Contract.Salary,
                },

                Projects = e.Projects?.Select(x => new ReadProject
                {
                    Id = x.Id,
                    Name = x.Name,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                }).ToList() ,

                TotalProject = e.Projects.Count(),                   
                HasActiveContract = e.Contract != null && e.Contract.EndDate >= DateTime.Now
            });

            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, CreateEmployee dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var employee = await _employeeRepo.GetById(id);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }

                var department = await _departmentRepo.GetById(dto.DepartmentId);
                if (department == null)
                {
                    return NotFound("Department not found");
                }
                employee.DepartmentId = dto.DepartmentId;
            

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;

        
            await _employeeRepo.SaveChanges();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _employeeRepo.GetById(id);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }


            bool hasActiveProjects = await _employeeRepo.HasActiveProjects(id);

            if (hasActiveProjects)
            {

                return BadRequest("Cannot delete employee with active projects");

            }

            await _employeeRepo.Delete(employee);
            return NoContent();
        }
       

    }
}
