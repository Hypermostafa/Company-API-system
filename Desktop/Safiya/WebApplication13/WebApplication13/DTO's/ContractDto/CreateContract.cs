using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ContractDto
{
    public class CreateContract
    {
        [Required]
        public string ContractNumber { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]

        public DateTime EndDate { get; set; }
        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
    }
}
