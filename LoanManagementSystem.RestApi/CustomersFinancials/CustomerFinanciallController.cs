using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.CustomersFinancials
{
    [Route("api/ CustomerFinancialls")]
    [ApiController]
    public class CustomerFinanciallController(CustomerFinanciallService service) : ControllerBase
    {

        [HttpPost("{customerId}")]
        public int Creat([FromRoute]int customerId,[FromBody]AddCustomerFinanciallDto dto)
        {
            return service.Add(customerId, dto);
        }

        [HttpPatch("{customerId}")]
        public void Update([FromRoute]int customerId, [FromBody] UpdateCustomerFinanciallDto dto)
        {
            service.Update(customerId, dto);
        }
    }
}
