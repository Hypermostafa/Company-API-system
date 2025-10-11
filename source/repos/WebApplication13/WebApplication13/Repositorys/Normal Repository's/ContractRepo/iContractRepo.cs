using WebApplication13.Repositorys.Generics;
using WebApplication13.Models;

namespace WebApplication13.Repositorys.Normal_Repository_s.ContractRepo
{   
    public interface iContractRepo :iGenericRepo<Contract>
    {
        Task<IEnumerable<Contract>> GetContractsByEmployeeId(int employeeId);
        Task<bool> HasAnotherActiveContract (int employeeId, int currentContractId);
    }
}
