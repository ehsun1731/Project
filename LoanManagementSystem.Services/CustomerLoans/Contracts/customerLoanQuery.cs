using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanQuery
    {
        public GetCustomerLoanStartDateAndLoanOfferIdDto GetCustomerLoanStartDateAndLoanOfferId(int customerLoanId);
        public bool IsClose(int customerLoanId);
        public double Rate(int customerLoanId);
        public List<GetCustomerLoanRefundingAndDelayedDto> GetRefundingAndDelayedReport();
        public List<HighRiskCustomersDto> HighRiskCustomersReport();
        public List<ClosedCustomerLoansDtos> ClosedCustomerLoansReport();
        public List<MounthlyIncomeReportDto> MonthlyIncomeReport();



    }
}