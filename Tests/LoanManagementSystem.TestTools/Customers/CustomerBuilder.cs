using LoanManagementSystem.Entities.Customers;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Customers
{
    public class CustomerBuilder
    {
        private readonly Customer _customer;

        public CustomerBuilder()
        {
            _customer = new Customer()
            {
                LastName = "karimi",
                Name = "ehsan",
                Email = "e@gmail.com",
                NationalCode = "33",
                PhoneNumber = "55",
                IsActive=false

            };
            
        }
        public CustomerBuilder WithIsActive(bool isActive)
        {
            _customer.IsActive = isActive;
            return this;
        }
        public Customer Build()
        {
            return _customer;
        }
    }
}
