using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanRepository(
        EfDataContext context) : CustomerLoanRepository
    {
        public void Add(CustomerLoan customerLoan)
        {
            context
                .Set<CustomerLoan>()
                .Add(customerLoan);
        }

        public CustomerLoan? FindApprovedById(int customerLoanId)
        {
            return context
                 .Set<CustomerLoan>()
                 .FirstOrDefault(_ =>
                 _.Id == customerLoanId &&
                 _.Status == CustomerLoanStatus.Approved);
        }

        public CustomerLoan? FindPendingById(int customerloanId)
        {
            return context
                .Set<CustomerLoan>()
                .FirstOrDefault(_ =>
                _.Id == customerloanId &&
                _.Status == CustomerLoanStatus.Pending);
        }

        public CustomerLoan? FindRefundingById(int customerLoanId)
        {
            return context
                .Set<CustomerLoan>()
                .FirstOrDefault(_ =>
                _.Id == customerLoanId &&
                _.Status == CustomerLoanStatus.Refunding);
        }

        public void Update(CustomerLoan customerloan)
        {
            context
                .Set<CustomerLoan>()
                .Update(customerloan); 
        }
    }
}
