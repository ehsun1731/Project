namespace LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions
{
    [Serializable]
    internal class CustomerLoanNotFound : Exception
    {
        public CustomerLoanNotFound()
        {
        }

        public CustomerLoanNotFound(string? message) : base(message)
        {
        }

        public CustomerLoanNotFound(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}