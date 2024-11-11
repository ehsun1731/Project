
using LoanManagementSystem.Application.Installments.Contracts;
using LoanManagementSystem.Application.Installments.Contracts.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagementSystem.RestApi.Installments
{
    [Route("api/Installments")]
    [ApiController]
    public class InstallmentsController(PayInstalmentHandler handler) : ControllerBase
    {
        [HttpPatch("/Pay")]
        public void UpdateStatusDelayedInstallmentHandler(int installmentId, PayCommand command)
        {
            handler.hanlder(installmentId, command);

        }
    }


}
