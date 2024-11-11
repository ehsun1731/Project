using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Services.Customers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Customers
{
    public class EFCustomerRepository(
        EfDataContext context) : CustomerRepository
    {
        public void Add(Customer customer)
        {
            context.Set<Customer>()
                .Add(customer);
        }

        public Customer? FindById(int customerId)
        {
           return context.Set<Customer>()
                .FirstOrDefault(_ =>
           _.Id == customerId);
        }

        public bool IsExist(int customerId)
        {
            return context
                .Set<Customer>()
                .Any(_ =>
                _.Id == customerId);
        }

        public bool IsExistAndActive(int customerId)
        {
            return context
                .Set<Customer>()
                .Any(_ =>
                _.Id == customerId &&
                _.IsActive == true);
        }

        public void Update(Customer customer)
        {
            context.Set<Customer>()
                .Update(customer);
        }
    }
}
