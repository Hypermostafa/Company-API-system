using WebApplication13.Repositorys.Generics;
using Microsoft.EntityFrameworkCore;
using WebApplication13.ApplicationDataBase;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.DepartmentRepo
{
    public class DepartmentRepo : GenericRepo<Department>, iDepartmentRepo
    {
        public DepartmentRepo(AppDbContext context) : base(context)
        {
        }


        public async Task<IEnumerable<Department>> GetAllWithEmployees()
        {
            var department =  await _context.Departments
              .Include(d => d.Employees)
              .OrderByDescending(d => d.Employees.Count)
              .ToListAsync();

            return department;
        }

        public async Task<bool> HasEmployees(int departmentId)
        {
            return await _context.Employees
               .AnyAsync(e => e.DepartmentId == departmentId);
        }
    }
}
