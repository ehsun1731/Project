using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanRepository(
        EfDataContext context) : CustomerLoanRepository
    {
        public void Add(CustomerLoan customerLoan)
        {
            context.Set<CustomerLoan>().Add(customerLoan);
        }
    }
}
