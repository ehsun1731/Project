using LoanManagementSystem.Entities.CustomerLoans.Contracts;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class HighRiskCustomersDto
    {
       

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerLastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string NationalCode { get; set; }
    }
}