namespace WebApplication13.DTO_s.ContractDto
{
    public class ReadContract
    {
        public int id { get; set; }
        public string contractNumber { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public decimal Salary { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
    }
}
