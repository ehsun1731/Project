
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Application.Installments.Contracts;
using LoanManagementSystem.Application.Installments.Contracts.Commands;

namespace LoanManagementSystem.Application.Installments
{
    public class PayInstalmentCommandHandler(
        UnitOfWork unitOfWork,
        InstallmentService installmentService,
        CustomerLoanService customerLoanService) :PayInstalmentHandler
    {
        public void hanlder(int installmentId, PayCommand command)
        {
            unitOfWork.Begin();
            try
            {
                var dto = new PayInstalmentDto()
                {
                    PayDate = command.PayDate
                };
                var customerloanDto = installmentService.Pay(installmentId, dto);
                customerLoanService.RefundingOrDelay(customerloanDto);
                unitOfWork.Commit();
            }

            catch (Exception e)
            {
                unitOfWork.Rollback();
                throw;
            }

        }
    }
}
