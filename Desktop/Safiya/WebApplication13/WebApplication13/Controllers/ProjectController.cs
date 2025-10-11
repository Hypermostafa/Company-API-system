using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.DTO_s.ProjectDto;
using WebApplication13.Models;
using WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo;
using WebApplication13.Repositorys.Normal_Repository_s.ProjectRepo;

namespace WebApplication13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly iProjectRepo _projectRepo;
        private readonly iEmployeeRepo _employeeRepo;

        public ProjectController(iProjectRepo projectRepo,iEmployeeRepo employeeRepo)
        {
            _projectRepo = projectRepo;
            _employeeRepo = employeeRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProject dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var project = new Project
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Budget = dto.Budget,
                Employees = new List<Employee>()
                
            };

            if (dto.Employees != null && dto.Employees.Any())
            {
                foreach (var employeeid in dto.Employees)
                {
                    var employee = await _employeeRepo.GetById(employeeid);
                    if (employee != null)
                    {
                        project.Employees.Add(employee);
                    }
                }
            }

            await _projectRepo.Create(project);
            await _projectRepo.SaveChanges();

            return Ok("The Project created");
        }



        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {

            bool ongoing = false;

            IEnumerable<Project> projects;

            if (ongoing)
            {
                projects = await _projectRepo.GetOngoingProjects();
            }
            else
            {
                projects = await _projectRepo.GetOngoingProjects();
            }

            var result = projects.Select(p => new ReadProject
            {
                Id = p.Id,
                Name = p.Name,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = p.Budget,
                EmployeeCount = p.Employees.Count,
                Employees = p.Employees.Select(e => new ReadEmployee
                {
                    Id = e.Id,
                    Name = e.Name,
                    Phone = e.Phone
                }).ToList()
            });

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, CreateProject dto)
        {
            var project = await _projectRepo.GetById(id);
            if (project == null) return NotFound();

            project.Name = dto.Name;
            project.StartDate = dto.StartDate;
            project.EndDate = dto.EndDate;
            project.Budget = dto.Budget;

          
            await _projectRepo.UpdateProjectEmployees(id, dto.Employees);

            await _projectRepo.Update(project); 
            await _projectRepo.SaveChanges();

            return Ok("Project updated successfully");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {

            var project = await _projectRepo.GetById(id);

            if (project == null)
            {
                return NotFound();
            }


            if (await _projectRepo.ProjectHasEmployees(id))
            {
                return BadRequest("Cannot delete project with assigned employees.");
            }

            await _projectRepo.Delete(project);
            await _projectRepo.SaveChanges();

            return NoContent();
        }


    }
}
