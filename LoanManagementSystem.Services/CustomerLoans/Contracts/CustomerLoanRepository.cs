using LoanManagementSystem.Entities.CustomerLoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanRepository
    {
        void Add(CustomerLoan customerLoan);
        CustomerLoan FindApprovedById(int customerLoanId);
      
        CustomerLoan FindPendingById(int customerloanId);
        CustomerLoan FindRefundingById(int customerLoanId);
        void Update(CustomerLoan customerloan);
    }
}
