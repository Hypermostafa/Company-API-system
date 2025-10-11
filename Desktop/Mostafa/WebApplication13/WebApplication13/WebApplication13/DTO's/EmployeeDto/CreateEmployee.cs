using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication13.DTO_s.EmployeeDto
{
    public class CreateEmployee
    {
        [Required]
        public string name { get; set; }
        [EmailAddress]
        public string email { get; set; }
        [Phone]
        public string phone { get; set; }

        [ForeignKey("DepartmentId")]
        [Required]
        public int DepartmentId { get; set; }
    }
}
