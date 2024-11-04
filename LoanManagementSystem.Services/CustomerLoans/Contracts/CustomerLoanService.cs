namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanService
    {
        int Add(int customerId, int loanOfferId);
    }
}