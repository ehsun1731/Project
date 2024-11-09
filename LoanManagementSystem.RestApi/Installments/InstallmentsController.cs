using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.Installments
{
    [Route("api/Installments")]
    [ApiController]
    public class InstallmentsController(UpdateStatusDelayedCustomerLoanHandler handler) : ControllerBase
    {
        [HttpPatch("/Delay")]
        public void UpdateStatusDelayedInstallmentHandler(int installmentId, UpdateStatusDelayedCustomerLoanCommand command)
        {
            handler.hanlder(installmentId, command);

        }
    }


}
