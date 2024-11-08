using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs
{
    public class GetCustomerLoanRefundingAndDelayedDto
    {
        public int CustomerLoanID { get; set; }
        public CustomerLoanStatus Status { get; set; }
        public double TotalPaid { get; set; }
        public int RemainingInstallmentsCount { get; set; }

    }
}