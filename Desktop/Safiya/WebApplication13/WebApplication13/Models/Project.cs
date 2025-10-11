using System.ComponentModel.DataAnnotations;

namespace WebApplication13.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Range(1,double.MaxValue)]
        public decimal Budget { get; set; }

        public ICollection<Employee> Employees { get; set; }


    }
}
