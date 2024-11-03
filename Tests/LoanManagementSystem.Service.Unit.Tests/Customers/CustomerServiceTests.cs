using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using LoanManagementSystem.TestTools.Customers;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LoanManagementSystem.Service.Unit.Tests.Customers
{
    public class CustomerServiceTests:BusinessIntegrationTest
    {
        private readonly CustomerService _sut;
        public CustomerServiceTests()
        {
            _sut = CustomerServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public async Task Creat_creat_a_customer_properly()
        {
            var dto = new AddCustomerDto()
            {
                Name="ehsan",
                LastName="karimi",

            };

            var actual =await _sut.Add(dto);
        }

    }
}
