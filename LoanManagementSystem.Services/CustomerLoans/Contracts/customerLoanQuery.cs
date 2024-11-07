using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface customerLoanQuery
    {
        public GetCustomerLoanStartDateAndLoanOfferIdDto GetCustomerLoanStartDateAndLoanOfferId(int customerLoanId);
        public bool IsClose(int customerLoanId);
    }
}