using System.ComponentModel.DataAnnotations;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ProjectDto
{
    public class ReadProject
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public decimal Budget { get; set; }

        public List<ReadEmployee> Employees { get; set; }

        public int EmployeeCount { get; set; }
    }
}
