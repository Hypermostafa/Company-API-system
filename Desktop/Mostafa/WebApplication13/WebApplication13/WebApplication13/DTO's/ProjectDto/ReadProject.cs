using System.ComponentModel.DataAnnotations;
using WebApplication13.DTO_s.EmployeeDto;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ProjectDto
{
    public class ReadProject
    {

        public int id { get; set; }

        public string name { get; set; }

        public DateTime startDate { get; set; }

        public DateTime? endDate { get; set; }

        public decimal budget { get; set; }

        public List<ReadEmployee> Employees { get; set; }

        public int EmployeeCount { get; set; }
    }
}
