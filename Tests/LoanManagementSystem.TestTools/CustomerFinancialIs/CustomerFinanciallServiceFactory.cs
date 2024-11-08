using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.CustomerFinancials;
using LoanManagementSystem.Persistence.Ef.Customers;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.CustomersFinancialIs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.CustomerFinancialIs
{
    public static class CustomerFinanciallServiceFactory
    {
        
        
        public static CustomerFinanciallService CreatService(EfDataContext context)
        {
            var unitOfWork = new EfUnitOfWork(context);
            var customerFinanaciallRepository = new EFCustomerFinancialRepository(context);
            var custoamerQuery = new EFCustomerQuery(context);
            var customerFinanciallQuery = new EFCustomerFinanciallQuery(context);
            return new CustomerFinanciallAppService(
                unitOfWork,
                customerFinanaciallRepository,
                custoamerQuery,
                customerFinanciallQuery
                );
        }
    }
}
