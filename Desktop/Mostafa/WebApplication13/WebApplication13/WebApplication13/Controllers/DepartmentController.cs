using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication13.DTO_s.DepartmentDto;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.Models;
using WebApplication13.Repositorys.Normal_Repository_s.DepartmentRepo;
using WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo;

namespace WebApplication13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly iDepartmentRepo _departmentRepo;
        private readonly iEmployeeRepo _employeeRepo;

        public DepartmentController(iDepartmentRepo departmentRepo, iEmployeeRepo employeeRepo)
        {
            _departmentRepo = departmentRepo;
            _employeeRepo = employeeRepo;
        }


        [HttpPost]
        public async Task<IActionResult> CreateDepartment(CreateDepartment dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var department = new Department
            {
                name = dto.name,
                location = dto.location
            };


            await _departmentRepo.Create(department);
            await _departmentRepo.SaveChanges();
            return Ok(department);

        }


        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentRepo.GetAllWithEmployees();

            var result = departments
                .Select(d => new ReadDepartment
                {
                    id = d.id,
                    name = d.name,
                    location = d.location,
                    employeeCount = d.Employees?.Count ?? 0,
                    employees = d.Employees
                        .Select(e => new ReadEmployee
                        {
                            id = e.id,
                            name = e.name,
                            email = e.email
                        }).ToList()
                })
                .OrderByDescending(d => d.employeeCount);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, CreateDepartment dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var department = await _departmentRepo.GetById(id);
            if (department == null)
            {
                return NotFound();
            }
            department.name = dto.name;
            department.location = dto.location;


            await _departmentRepo.Update(department);
            await _departmentRepo.SaveChanges();
            return Ok(department);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _departmentRepo.GetById(id);
            if (department == null)
            {
                return NotFound();
            }
            bool hasEmployees = await _departmentRepo.HasEmployees(id);
            if (hasEmployees)
            {
                return BadRequest();
            }
            await _departmentRepo.Delete(department);
            await _departmentRepo.SaveChanges();
            return Ok(department);
        }

    }
}
