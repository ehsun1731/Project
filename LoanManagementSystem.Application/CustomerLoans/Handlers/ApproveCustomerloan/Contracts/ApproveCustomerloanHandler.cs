using LoanManagementSystem.Application.CustomerLoans.Handlers.ApproveCustomerloan.Contracts.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan.Contracts
{
    public interface ApproveCustomerloanHandler
    {
        public void Handler(int customerLoanId, ApproveCustomerLoanCommand command);
    }
}
