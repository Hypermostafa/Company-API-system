using WebApplication13.Repositorys.Generics;
using Microsoft.EntityFrameworkCore;
using WebApplication13.ApplicationDataBase;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.ContractRepo
{
    public class ContractRepo : GenericRepo<Contract>, iContractRepo
    {
        public ContractRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Contract>> GetContractsByEmployeeId(int employeeId)
        {
            return await _context.Contracts
               .Where(c => c.EmployeeId == employeeId)
               .Include(c => c.Employee)
               .ToListAsync();
        }

        public async Task<bool> HasAnotherActiveContract(int employeeId, int currentContractId)
        {
            return await _context.Contracts
                .AnyAsync(c => c.EmployeeId == employeeId
                               && c.Id != currentContractId
                               && (c.endDate == null || c.endDate >= DateTime.Now));
        }

    }
}
