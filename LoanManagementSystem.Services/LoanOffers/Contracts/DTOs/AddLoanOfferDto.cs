using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Services.LoanOffers.Contracts.DTOs
{
    public class AddLoanOfferDto
    {
        public LoanType Type { get; set; }
        public double DurationAsMounth { get; set; }
        public double TotalAmount { get; set; }
   
        
    }
}