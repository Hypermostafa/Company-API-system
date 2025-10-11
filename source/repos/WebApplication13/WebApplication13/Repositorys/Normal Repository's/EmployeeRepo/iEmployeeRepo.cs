using WebApplication13.Repositorys.Generics;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo
{
    public interface iEmployeeRepo : iGenericRepo<Employee> 
    {

        Task<IEnumerable<Employee>> GetAllDetails();

        Task<bool> HasActiveProjects(int employeeId);

     

    }
}
