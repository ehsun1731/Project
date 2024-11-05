using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanService
    {
        int Add(int customerId, int loanOfferId);
        double Approvment(int customerId,GetFinanciallCustomerDto dto);
    }
}