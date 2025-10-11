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
      
        public int id { get; set; }
  
        public string name { get; set; }
   
        public string email { get; set; }

        public string phone { get; set; }


        public ReadDepartment Department { get; set; }

        public ReadContract Contract { get; set; }

        // many to many
        public List<ReadProject> Projects { get; set; }

        public bool hasactivecontract {  get; set; }
        
        public int totalproject {  get; set; }

    }
}
