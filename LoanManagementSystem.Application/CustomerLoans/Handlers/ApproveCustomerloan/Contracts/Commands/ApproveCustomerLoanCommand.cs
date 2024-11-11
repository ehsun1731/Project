using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Application.CustomerLoans.Handlers.ApproveCustomerloan.Contracts.Commands
{
    public class ApproveCustomerLoanCommand
    {
        public DateTime StartDate { get; set; }
    }
}
