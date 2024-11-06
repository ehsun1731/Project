using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts
{
    public interface UpdateStatusRefundingCustomerloanHandler
    {
        public void Handler(int customerLoanId, UpdateStatusRefundingCustomerLoanCommand command);
    }
}
