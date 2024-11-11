using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanQuery
    {
       
     
        public List<GetCustomerLoanRefundingAndDelayedDto> GetRefundingAndDelayedReport();
        public List<HighRiskCustomersDto> HighRiskCustomersReport();
        public List<ClosedCustomerLoansDtos> ClosedCustomerLoansReport();
        public List<MounthlyIncomeReportDto> MonthlyIncomeReport();
        





    }
}