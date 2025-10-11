using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebApplication13.Models;
using WebApplication13.DTO_s.DepartmentDto;
using WebApplication13.DTO_s.ContractDto;
using WebApplication13.DTO_s.ProjectDto;

namespace WebApplication13.DTO_s.EmployeeDto
{
    public class ReadEmployee
    {
      
        public int Id { get; set; }
  
        public string Name { get; set; }
   
        public string Email { get; set; }

        public string Phone { get; set; }


        public ReadDepartment Department { get; set; }

        public ReadContract Contract { get; set; }

        public List<ReadProject> Projects { get; set; }

        public bool HasActiveContract {  get; set; }
        
        public int TotalProject {  get; set; }

    }
}
