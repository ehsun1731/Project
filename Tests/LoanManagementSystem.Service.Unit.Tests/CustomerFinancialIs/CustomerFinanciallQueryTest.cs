using FluentAssertions;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Persistence.Ef.CustomerFinancials;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.TestTools.CustomerFinancialIs;
using LoanManagementSystem.TestTools.Customers;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LoanManagementSystem.Service.Unit.Tests.CustomerFinancialIs
{
    public class CustomerFinanciallQueryTest:BusinessIntegrationTest
    {
        private readonly CustomerFinanciallRepository _sut;
        public CustomerFinanciallQueryTest()
        {
            _sut = new EFCustomerFinancialRepository(SetupContext);
        }





    [Fact]
    public void Get_find_financiall_by_customer_id_properly()
    {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinancial = 
                new CustomerFinanciallBuilder()
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinancial);

            var actual = _sut.FindByCustomerId(customer.Id);

            var expected = ReadContext.Set<CustomerFinancial>().Single();
            expected.Income.Should().Be(actual.Income);
            expected.Property.Should().Be(actual.Property);
            expected.JobType.Should().Be(actual.JobType);

    }
       








    }

}
