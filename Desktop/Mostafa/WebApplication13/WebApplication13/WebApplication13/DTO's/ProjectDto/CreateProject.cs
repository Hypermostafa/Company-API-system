using System.ComponentModel.DataAnnotations;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ProjectDto
{
    public class CreateProject
    {
        [Required]
        public string name { get; set; }
        [Required]
        public DateTime startDate { get; set; }

        public DateTime? endDate { get; set; }

        [Range(1, double.MaxValue)]
        public decimal budget { get; set; }

        
        public List<int> Employees { get; set; }
    }
}
