using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.Customers
{
    [Route("api/Customers")]
    [ApiController]
    public class CustomerController(CustomerService service) : ControllerBase
    {
        [HttpPost]
        public int Add(AddCustomerDto dto)
        {
            return service.Add(dto);
        }
        [HttpPatch("{customerId}/Registeration")]
        public void Registeration([FromRoute] int customerId)
        {
            service.Register(customerId);
        }
        [HttpPatch]
        public void Update(int id, UpdateCustomerDto dto)
        {
            service.Update(id, dto);
        }



    }
}
