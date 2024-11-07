using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts.Commands;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler
{
    public class UpdateStatusDelayedCustomerLoanCommandHandler(
        UnitOfWork unitOfWork,
        InstallmentService installmentService,
        CustomerLoanService customerLoanService) : UpdateStatusDelayedCustomerLoanHandler
    {
        public void hanlder(int installmentId, UpdateStatusDelayedCustomerLoanCommand command)
        {
            unitOfWork.Begin();
            try
            {
                var dto = new PayInstalmentDto()
                {
                    PayDate = command.PayDate
                };
                var UpdateStatusDeyaedCustomerLoanDto = installmentService.Pay(installmentId, dto);
                customerLoanService.Delayed(UpdateStatusDeyaedCustomerLoanDto);
            }

            catch (Exception e)
            {
                unitOfWork.Rollback();
                throw;
            }
            
    }
    }
}
