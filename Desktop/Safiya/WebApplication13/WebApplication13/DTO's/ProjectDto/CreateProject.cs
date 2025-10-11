using System.ComponentModel.DataAnnotations;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ProjectDto
{
    public class CreateProject
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Budget { get; set; }

        
        public List<int> Employees { get; set; }
    }
}
