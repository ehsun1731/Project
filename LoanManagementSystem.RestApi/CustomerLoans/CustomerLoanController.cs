using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts.DTOs;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts;
using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.CustomerLoans
{
    [Route("api/CustomerLoans")]
    [ApiController]
    public class CustomerLoanController(
        CustomerLoanService service,
        CustomerLoanQuery query,
        UpdateStatusRefundingCustomerloanHandler handler) : ControllerBase
    {
        [HttpPost("/Pending")]
        public int Creat([FromQuery] int customerId, [FromQuery] int loanOfferId)
        {
            return service.Add(customerId, loanOfferId);
        }


        [HttpPatch("/AproveOrReject")]
        public double Approvment(int customerloanId)
        {
            return service.Approvment(customerloanId);

        }
        [HttpPatch("/Close")]
        public void Close(int customerLoanId)
        {
            service.Close(customerLoanId);
        }
        [HttpPatch("/Refunding")]
        public void Refunding(int customerLoanId, UpdateStatusRefundingCustomerLoanCommand command)
        {
            handler.Handler( customerLoanId,  command);
        }
        [HttpGet("/GetRefundingAndDelayedReport")]
        public List<GetCustomerLoanRefundingAndDelayedDto> GetRefundingAndDelayedReport()
        {
            return query.GetRefundingAndDelayedReport();
        }
        [HttpGet("/HighRiskCustomersReport")]
        public List<HighRiskCustomersDto> HighRiskCustomersReport()
        {
            return query.HighRiskCustomersReport();
        }
        [HttpGet("/ClosedCustomerLoansReport")]
        public List<ClosedCustomerLoansDtos> ClosedCustomerLoansReport()
        {
           return query.ClosedCustomerLoansReport();
        }
        [HttpGet("/MonthlyIncomeReport")]
        public List<MounthlyIncomeReportDto> MonthlyIncomeReport()
        {
            return query.MonthlyIncomeReport();
        }

       






    }
}
