using Microsoft.EntityFrameworkCore;
using WebApplication13.ApplicationDataBase;
using WebApplication13.Models;
using WebApplication13.Repositorys.Generics;

namespace WebApplication13.Repositorys.Normal_Repository_s.ProjectRepo
{
    public class ProjectRepo : GenericRepo<Project>, iProjectRepo
    {
        public ProjectRepo(AppDbContext context) : base(context)
        {

        }

        public async Task<IEnumerable<Project>> GetOngoingProjects()
        {
            var project = await _context.Projects
                .Include(p => p.Employees)
                .Where(p => p.endDate == null || p.endDate >= DateTime.Now)
            .ToListAsync();

            return project;
        }


        public async Task<IEnumerable<Project>> GetProjectWithEmployees()
        {
            var project = await _context.Projects
                        .Include(ep => ep.Employees)
                        .ToListAsync();

            return project;
        }

        public async Task<IEnumerable<Project>> GetProjectWithEmployeesById(int id)
        {
            var project = await _context.Projects
            .Include(ep => ep.Employees)
            .ToListAsync();

            return project;
        }

        public async Task<bool> ProjectHasEmployees(int projectId)
        {
            var project = await _context.Projects
                .Where(p => p.id == projectId)
                .SelectMany(p => p.Employees)
                .AnyAsync();
            return project;
        }
    }
}
