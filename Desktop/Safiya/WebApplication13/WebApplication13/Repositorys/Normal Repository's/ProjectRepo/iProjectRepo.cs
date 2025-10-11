using WebApplication13.Repositorys.Generics;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.ProjectRepo
{
    public interface iProjectRepo : iGenericRepo<Project>
    {
        Task<IEnumerable<Project>> GetOngoingProjects();
        Task<IEnumerable<Project>> GetProjectWithEmployees();

        Task<bool> ProjectHasEmployees(int projectId);

        Task UpdateProjectEmployees(int projectId, List<int> employeeIds);


    }
}
