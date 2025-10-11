using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication13.Models
{
    public class Employee
    {
        [Key]
        public int Id {  get; set; }
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }

        [ForeignKey("DepartmentId")]
        [Required]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<Project> Projects { get; set; }

        public Contract Contract { get; set; }
    }
}
