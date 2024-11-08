using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan
{
    public class UpdateStatusRefundingCustomerLoanCommandHandler (
        UnitOfWork unitOfWork,
        InstallmentService installmentService,
        CustomerLoanService customerLoanService) : UpdateStatusRefundingCustomerloanHandler

    {
        public void Handler(int customerLoanId,UpdateStatusRefundingCustomerLoanCommand command)
        {
            unitOfWork.Begin();
            try
            {
                var dto = new UpdateStatusRefundCustomerLoanDto()
                {
                    StartDate=command.StartDate
                };
                customerLoanService.Refunding(customerLoanId,dto);

                installmentService.AddRange(customerLoanId);
            }
            catch (Exception e)
            {
                unitOfWork.Rollback();
                throw;
            }


        }
    }
}
