using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.CustomerFinancials;
using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Persistence.Ef.Customers;
using LoanManagementSystem.Persistence.Ef.Installments;
using LoanManagementSystem.Persistence.Ef.LoanOffers;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.CustomerLoans
{
    public static class CustomerLoanServiceFactory
    {
        public static CustomerLoanService CreatService(EfDataContext context)
        {
            var customerLoanRepository = new EFCustomerLoanRepository(context);
            var unitOfWork = new EfUnitOfWork(context);
            var loanOfferRepository = new EFLoanOfferRepository(context);
            var customerRepository = new EFCustomerRepository(context);
            var customerFinanciallRepository = new EFCustomerFinancialRepository(context);
            var installmentQuery = new EFInstallmentQueries(context);
            return new CustomerLoanAppService(
                unitOfWork,
                customerLoanRepository,
                customerRepository,
                loanOfferRepository,
                customerFinanciallRepository,
                installmentQuery);
        }

    }
}
