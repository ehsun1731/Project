using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.CustomerFinancials
{
    public class EFCustomerFinancialRepository(
        EfDataContext context) : CustomerFinanciallRepository
    {
        public void Add(CustomerFinancial customerFinanciall)
        {
            context
                .Set<CustomerFinancial>()
                .Add(customerFinanciall);
        }

        public CustomerFinancial? FindByCustomerId(int customerId)
        {
            return context
                .Set<CustomerFinancial>()
                .SingleOrDefault(_ => _.CustomerId == customerId);
        }

        public GetFinanciallCustomerDto? GetByCustomerId(int customerId)
        {
          return context.Set<CustomerFinancial>()
                .Where(_ => _.CustomerId == customerId)
                .Select(_ => new GetFinanciallCustomerDto()
            {
                    Income=_.Income,
                    Property=_.Property,
                    JobType=_.JobType
            }).FirstOrDefault();
           
        }

        public bool IsCustomerFinanciallExist(int customerId)
        {
            return context.Set<CustomerFinancial>().Any(_ => _.CustomerId == customerId);
        }

        public void Update(CustomerFinancial customerFinanciall)
        {
            context
                .Set<CustomerFinancial>()
                .Update(customerFinanciall);
        }
    }
}
