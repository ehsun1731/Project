using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts
{
    public interface UpdateStatusDelayedCustomerLoanHandler
    {
        public void hanlder(int installmentId, UpdateStatusDelayedCustomerLoanCommand command);
    }
}
