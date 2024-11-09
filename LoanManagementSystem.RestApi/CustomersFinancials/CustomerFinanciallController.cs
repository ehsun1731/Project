using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.CustomersFinancials
{
    [ApiController]
    [Route("api/ CustomerFinancialls")]
    public class CustomerFinanciallController(CustomerFinanciallService service) : ControllerBase
    {

        [HttpPost]
        public int Creat(int customerId, AddCustomerFinanciallDto dto)
        {
            return service.Add(customerId, dto);
        }

        [HttpPatch]
        public void Update(int customerId,  UpdateCustomerFinanciallDto dto)
        {
            service.Update(customerId, dto);
        }
    }
}
