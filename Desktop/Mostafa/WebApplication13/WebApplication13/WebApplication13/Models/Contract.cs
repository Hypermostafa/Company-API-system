using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication13.Models
{

    [Index(nameof(contractnumber) ,IsUnique = true)]
    public class Contract
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string contractnumber { get; set; }
        [Required]
        public DateTime startDate { get; set; }
        [Required]
       
        public DateTime endDate { get; set; }
        [Range(1, double.MaxValue)]
        public decimal salary { get; set; }

        public Employee Employee { get; set; }

        [ForeignKey("EmployeeId")]
        public int EmployeeId { get; set; }


    }
}
