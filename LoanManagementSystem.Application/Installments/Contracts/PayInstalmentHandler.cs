using LoanManagementSystem.Application.Installments.Contracts.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.Installments.Contracts
{
    public interface PayInstalmentHandler
    {
        public void hanlder(int installmentId, PayCommand command);
    }
}
