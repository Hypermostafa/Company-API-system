using WebApplication13.DTO_s.EmployeeDto;

namespace WebApplication13.DTO_s.DepartmentDto
{
    public class ReadDepartment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int EmployeeCount { get; set; }
        public ICollection<ReadEmployee> Employees { get; set; }
    }
}
