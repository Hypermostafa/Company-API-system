using System.ComponentModel.DataAnnotations;

namespace WebApplication13.DTO_s.DepartmentDto
{
    public class CreateDepartment
    {
        [Required]
        public string Name { get; set; }

        public string Location { get; set; }
    }
}
