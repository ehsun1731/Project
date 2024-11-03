using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.Customers;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.Customers;
using LoanManagementSystem.Services.Customers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Customers
{
   public static class CustomerServiceFactory
    {
        public static CustomerService CreatService(EfDataContext context)
        {
            var customerRepository = new EFCustomerRepository(context);
            var unitOfWork = new EfUnitOfWork(context);
            return new CustomerAppService(unitOfWork,customerRepository);
        }

       
    }
}
