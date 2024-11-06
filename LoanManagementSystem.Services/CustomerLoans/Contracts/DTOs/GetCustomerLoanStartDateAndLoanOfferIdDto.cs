namespace LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs
{
    public class GetCustomerLoanStartDateAndLoanOfferIdDto
    {
        public DateTime? StartDate { get; set; }
        public int LoanOfferId { get; set; }
    }
}