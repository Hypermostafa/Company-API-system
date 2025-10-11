namespace WebApplication13.DTO_s.ContractDto
{
    public class ReadContract
    {
        public int Id { get; set; }
        public string ContractNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Salary { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
    }
}
