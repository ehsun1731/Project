using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.LoanOffers
{
    [Route("api/LoanOffers")]
    [ApiController]
    public class LoanOfferController(LoanOfferService service) : ControllerBase
    {
        [HttpPost]
        public int Creat([FromBody]AddLoanOfferDto dto)
        {
           return service.Add(dto);
        }
    }
}
