namespace LoanManagementSystem.Services.Customers.Contracts.DTOs
{
    public class AddCustomerDto
    {
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string NationalCode { get; set; }

    }
}