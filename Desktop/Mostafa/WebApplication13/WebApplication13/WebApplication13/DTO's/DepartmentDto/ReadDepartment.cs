using WebApplication13.DTO_s.EmployeeDto;

namespace WebApplication13.DTO_s.DepartmentDto
{
    public class ReadDepartment
    {
        public int id { get; set; }
        public string name { get; set; }
        public string location { get; set; }
        public int employeeCount { get; set; }
        public ICollection<ReadEmployee> employees { get; set; }
    }
}
