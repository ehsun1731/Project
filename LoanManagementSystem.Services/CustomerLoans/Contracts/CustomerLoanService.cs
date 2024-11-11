using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanService
    {
        int Add(int customerId, int loanOfferId);
        void Approvment(int customerloanId, UpdateStatusApproveCustomerLoanDto dto);
        void RefundingOrDelay(DelayedOrRefundingCustomerLoanDto dto);
        void Close(int customerLoanId);
        bool DoesClose(int customerLoanId);
        double Rate(int customerLoanId);


    }
}