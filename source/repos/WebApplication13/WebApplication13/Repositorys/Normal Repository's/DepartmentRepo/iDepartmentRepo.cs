using WebApplication13.Repositorys.Generics;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.DepartmentRepo
{
    public interface iDepartmentRepo : iGenericRepo<Department>
    {
        Task<IEnumerable<Department>> GetAllWithEmployees();
        Task<bool> HasEmployees(int departmentId);
    }
}
