using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs
{
    public class GetFinanciallCustomerDto
    {
        public double Income { get; set; }
        public Job JobType { get; set; }
        public double Property { get; set; }
    }
}