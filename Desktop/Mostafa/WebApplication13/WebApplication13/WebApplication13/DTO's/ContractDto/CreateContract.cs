using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebApplication13.Models;

namespace WebApplication13.DTO_s.ContractDto
{
    public class CreateContract
    {
        [Required]
        public string contractnumber { get; set; }
        [Required]
        public DateTime startDate { get; set; }
        [Required]

        public DateTime endDate { get; set; }
        [Range(1, double.MaxValue)]
        public decimal salary { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }
    }
}
