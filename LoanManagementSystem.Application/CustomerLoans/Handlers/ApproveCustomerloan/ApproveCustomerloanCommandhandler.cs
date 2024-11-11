using LoanManagementSystem.Application.CustomerLoans.Handlers.ApproveCustomerloan.Contracts.Commands;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan
{
    public class ApproveCustomerloanCommandhandler(
        UnitOfWork unitOfWork,
        CustomerLoanService customerLoanService,
        InstallmentService installmentService): ApproveCustomerloanHandler
    {

        public void Handler(int customerLoanId,ApproveCustomerLoanCommand command)
        {
            unitOfWork.Begin();
                try
            {
                var dto = new UpdateStatusApproveCustomerLoanDto()
                {
                    StartDate = command.StartDate
                };
                customerLoanService.Approvment(customerLoanId,dto);
                installmentService.AddInstallments(customerLoanId);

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
