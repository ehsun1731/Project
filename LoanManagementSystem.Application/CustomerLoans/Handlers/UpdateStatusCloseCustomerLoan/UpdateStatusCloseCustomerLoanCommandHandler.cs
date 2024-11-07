using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusCloseCustomerLoan.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusCloseCustomerLoan
{
    public class UpdateStatusCloseCustomerLoanCommandHandler
        (customerLoanQuery customerLoanQuery,
        CustomerLoanService customerLoanService,
        UnitOfWork unitOfWork): UpdateStatusCloseCustomerLoanHandler
    {
        public void Handler(int customerLoanId)
        {

            unitOfWork.Begin();
            try
            {
                var isClose = customerLoanQuery.IsClose(customerLoanId);
                customerLoanService.Close(customerLoanId, isClose);
            }

            catch (Exception )
            {
                unitOfWork.Rollback();
                throw;
            }
        }
    }
}
