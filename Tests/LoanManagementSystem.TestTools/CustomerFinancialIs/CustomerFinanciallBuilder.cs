using LoanManagementSystem.Entities.CustomersFinancialIs;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.TestTools.CustomerFinancialIs
{
    public class CustomerFinanciallBuilder
    {
        private readonly CustomerFinancial _customerFinanciall;

        public CustomerFinanciallBuilder()
        {
            _customerFinanciall = new CustomerFinancial
            {

                Income = 1,
                JobType = Job.Unemployed,
                Property = 1,
                CustomerId = 1

            };
            
        }

        public CustomerFinanciallBuilder WithCustomerId (int id)
        {
            _customerFinanciall.CustomerId = id;
            return this;
        }
        public CustomerFinanciallBuilder WithJobType(Job job)
        {
            _customerFinanciall.JobType = job;
            return this;
        }

             public CustomerFinanciallBuilder WithIncome(double income)
        {
            _customerFinanciall.Income = income;
            return this;
        }
             public CustomerFinanciallBuilder WithProperty(double property)
        {
            _customerFinanciall.Property = property;
            return this;
        }

        public CustomerFinancial Build()
        {
            return _customerFinanciall;
        }
    }
}
