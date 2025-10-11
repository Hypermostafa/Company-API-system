using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication13.Models;
using WebApplication13.DTO_s.ContractDto;
using WebApplication13.Repositorys.Normal_Repository_s.ContractRepo;
using WebApplication13.Repositorys.Normal_Repository_s.EmployeeRepo;

namespace WebApplication13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractController : ControllerBase
    {
        private readonly iContractRepo _contractRepo;
        private readonly iEmployeeRepo _employeeRepo;

        public ContractController(iContractRepo contractRepo ,iEmployeeRepo employeeRepo)
        {
            _contractRepo = contractRepo;
            _employeeRepo = employeeRepo;
        }


        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetContractsByEmployeeId(int employeeId)
        {
            var contracts = await _contractRepo.GetContractsByEmployeeId(employeeId);

            var result = contracts.Select(c => new ReadContract
            {
                id = c.Id,
                contractNumber = c.contractnumber,
                startDate = c.startDate,
                endDate = c.endDate,
                Salary = c.salary,
                EmployeeId = c.EmployeeId,
                EmployeeName = c.Employee?.name
            });

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateContract(CreateContract dto)
        {
            var contract = new Contract
            {
                contractnumber = dto.contractnumber,
                startDate = dto.startDate,
                endDate = dto.endDate,
                salary = dto.salary,
                EmployeeId = dto.EmployeeId
            };

            await _contractRepo.Create(contract);
            await _contractRepo.SaveChanges();

            var readDto = new ReadContract
            {
                id = contract.Id,
                contractNumber = contract.contractnumber,
                startDate = contract.startDate,
                endDate = contract.endDate,
                Salary = contract.salary,
                EmployeeId = contract.EmployeeId,
                EmployeeName = contract.Employee.name
                
            };

            return Ok(readDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContract(int id, CreateContract dto)
        {
   
            var contract = await _contractRepo.GetById(id);
            if (contract == null)
                return NotFound("Contract not found.");


            contract.salary = dto.salary;
            contract.startDate = dto.startDate;
            contract.endDate = dto.endDate;

            _contractRepo.Update(contract);
            await _contractRepo.SaveChanges();

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContract(int id)
        {
            var contract = await _contractRepo.GetById(id);
            if (contract == null)
            {
                return NotFound();
            }
            var employee = await _employeeRepo.GetById(contract.EmployeeId);

            if (employee == null)
            {
                return NotFound();
            }
            
            bool canDelete =
                (contract.endDate < DateTime.Now) ||
                await _contractRepo.HasAnotherActiveContract(employee.id, contract.Id);

            if (!canDelete)
            {
                return BadRequest();
            }
            await _contractRepo.Delete(contract);   
            await _contractRepo.SaveChanges();

            return Ok();
        }


    }
}
