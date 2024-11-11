
using LoanManagementSystem.Application.CustomerLoans.Handlers.ApproveCustomerloan.Contracts.Commands;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan.Contracts;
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
        ApproveCustomerloanHandler handler) : ControllerBase
    {
        [HttpPost("/Pending")]
        public int Creat([FromQuery] int customerId, [FromQuery] int loanOfferId)
        {
            return service.Add(customerId, loanOfferId);
        }


        [HttpPatch("/AproveOrReject")]
        public void Approvment(int customerloanId,ApproveCustomerLoanCommand command)
        {
            handler.Handler(customerloanId,command);

        }
        [HttpPatch("/Close")]
        public void Close(int customerLoanId)
        {
            service.Close(customerLoanId);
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
