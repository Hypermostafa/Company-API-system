using WebApplication13.Repositorys.Generics;
using Microsoft.EntityFrameworkCore;
using WebApplication13.ApplicationDataBase;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo
{
    public class EmployeeRepo : GenericRepo<Employee>, iEmployeeRepo
    {

        public EmployeeRepo(AppDbContext context) : base(context)
        {

        }

        public async Task<IEnumerable<Employee>> GetAllDetails()
        {
           var employee = await _context.Employees
                .Include(o => o.Department)
                .Include(o => o.Contract)
                .Include(o => o.Projects)
                .ToListAsync();

            return employee;

        }



       

        public async Task<bool> HasActiveProjects(int employeeId)
        {
            var employee = await _context.Projects
                .AnyAsync(p => p.Employees
                .Any(e => e.Id == employeeId) && (p.EndDate >= DateTime.Now));

            return employee;
        }





    }
}
