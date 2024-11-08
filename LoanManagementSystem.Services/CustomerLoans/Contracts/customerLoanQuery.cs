using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanQuery
    {
        public GetCustomerLoanStartDateAndLoanOfferIdDto GetCustomerLoanStartDateAndLoanOfferId(int customerLoanId);
        public bool IsClose(int customerLoanId);
        public double Rate(int customerLoanId);
    }
}