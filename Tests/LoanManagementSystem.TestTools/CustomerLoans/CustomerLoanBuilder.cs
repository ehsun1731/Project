using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Entities.LoanOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.TestTools.CustomerLoans
{
    public class CustomerLoanBuilder
    {
        private readonly CustomerLoan _customerLoan;
        public CustomerLoanBuilder()
        {
            _customerLoan = new CustomerLoan()
            {

                Status = CustomerLoanStatus.Pending,
                LoanOfferId = 1,
                CustomerId = 1


            };

        }
        public CustomerLoanBuilder WithloanOfferId(int id)
        {
            _customerLoan.LoanOfferId = id;
            return this;
        }
        public CustomerLoanBuilder WithCustomerId(int id)
        {
            _customerLoan.CustomerId = id;
            return this;
        }
        public CustomerLoan Build()
        {
            return _customerLoan;
        }

    }
}
