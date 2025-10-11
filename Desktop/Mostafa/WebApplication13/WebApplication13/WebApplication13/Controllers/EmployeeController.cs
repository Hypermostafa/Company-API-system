 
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
                name = dto.name,
                email = dto.email,
                phone = dto.phone,
                DepartmentId = dto.DepartmentId
            };

    
            await _employeeRepo.Create(employee);
            await _employeeRepo.SaveChanges();

            return Ok(new
            {
                employee.id,
                employee.name,
                employee.email,
                employee.phone,
                employee.DepartmentId
            });
        }



        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepo.GetAllDetails();

            var result = employees.Select(e => new ReadEmployee
            {
                id = e.id,
                name = e.name,
                phone = e.phone,
                email = e.email,

                Department = e.Department == null ? null : new ReadDepartment
                {
                    id = e.Department.id,
                    name = e.Department.name,
                    location = e.Department.location
                },

                Contract = e.Contract == null ? null : new ReadContract
                {
                    id = e.Contract.Id,
                    startDate = e.Contract.startDate,
                    endDate = e.Contract.endDate,
                    Salary = e.Contract.salary,
                },

                Projects = e.Projects?.Select(x => new ReadProject
                {
                    id = x.id,
                    name = x.name,
                    startDate = x.startDate,
                    endDate = x.endDate,
                }).ToList() ,

                totalproject = e.Projects.Count(),                    //2025/10/11 5:00    //2025/10/11 4:12 
                hasactivecontract = e.Contract != null && e.Contract.endDate >= DateTime.Now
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
            

            employee.name = dto.name;
            employee.email = dto.email;
            employee.phone = dto.phone;

            //safiya's discovery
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
