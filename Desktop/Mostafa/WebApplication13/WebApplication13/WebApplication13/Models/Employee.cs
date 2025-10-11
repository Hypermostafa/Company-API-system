using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication13.Models
{
    public class Employee
    {
        [Key]
        public int id {  get; set; }
        [Required]
        public string name { get; set; }
        [EmailAddress]
        public string email { get; set; }
        [Phone]
        public string phone { get; set; }

        [ForeignKey("DepartmentId")]
        [Required]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<Project> Projects { get; set; }

        public Contract Contract { get; set; }
    }
}
