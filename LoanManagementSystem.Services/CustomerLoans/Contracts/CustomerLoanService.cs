using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanService
    {
        int Add(int customerId, int loanOfferId);
        double Approvment(int customerId);
        void Delayed(UpdateStatusDelayedCustomerLoanDto dto);
        void Refunding(int id, UpdateStatusRefundCustomerLoanDto dto);
        public void Close(int customerLoanId, bool isClose);


    }
}