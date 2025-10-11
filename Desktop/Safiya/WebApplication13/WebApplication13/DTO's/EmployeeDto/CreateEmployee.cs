using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication13.DTO_s.EmployeeDto
{
    public class CreateEmployee
    {
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }

        [ForeignKey("DepartmentId")]
        [Required]
        public int DepartmentId { get; set; }
    }
}
