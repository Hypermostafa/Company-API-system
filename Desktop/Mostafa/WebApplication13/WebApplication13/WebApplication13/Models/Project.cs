using System.ComponentModel.DataAnnotations;

namespace WebApplication13.Models
{
    public class Project
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public DateTime startDate { get; set; }

        public DateTime? endDate { get; set; }

        [Range(1,double.MaxValue)]
        public decimal budget { get; set; }

        public ICollection<Employee> Employees { get; set; }


    }
}
