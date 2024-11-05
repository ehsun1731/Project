using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.CustomerLoans
{
    [Route("api/CustomerLoans")]
    [ApiController]
    public class CustomerLoanController(CustomerLoanService service) : ControllerBase
    {
        [HttpPost]
        public int Creat([FromQuery]int customerId, [FromQuery]int loanOfferId)
        {
            return service.Add(customerId, loanOfferId);
        }
        [HttpPatch("aprove")]
        public double Approvment(int customerloanId, GetFinanciallCustomerDto dto)
        {
         var rate= service.Approvment(customerloanId, dto);
            return rate;
        }



    }
}
