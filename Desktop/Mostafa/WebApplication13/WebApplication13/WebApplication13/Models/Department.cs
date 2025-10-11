using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace WebApplication13.Models
{
    [Index(nameof(name), IsUnique = true)]
    public class Department
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        
        public string location { get; set; }

        public ICollection<Employee> Employees  { get; set; }
    }
}
