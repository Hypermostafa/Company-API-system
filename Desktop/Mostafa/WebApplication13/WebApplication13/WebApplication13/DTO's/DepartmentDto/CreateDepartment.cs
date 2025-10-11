using System.ComponentModel.DataAnnotations;

namespace WebApplication13.DTO_s.DepartmentDto
{
    public class CreateDepartment
    {
        [Required]
        public string name { get; set; }

        public string location { get; set; }
    }
}
