using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Exeptions;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans
{
    public class CustomerLoanAppService(
        UnitOfWork unitOfWork,
        CustomerLoanRepository customerLoanRepository,
        CustomerRepository customerRepository,
         LoanOfferRepository loanOfferRepository) : CustomerLoanService
    {
        public int Add(int customerId, int loanOfferId)
        {
            if (!customerRepository.IsExist(customerId))
                throw new CustomerNotFound();
            if (!loanOfferRepository.IsExist(loanOfferId))
                throw new LoanOfferNotFound();

            var customerLoan = new CustomerLoan()
            {
                CustomerId=customerId,
                LoanOfferId=loanOfferId
            };
            customerLoanRepository.Add(customerLoan);
            unitOfWork.Save();
            return customerLoan.Id;

        }
    }
}
