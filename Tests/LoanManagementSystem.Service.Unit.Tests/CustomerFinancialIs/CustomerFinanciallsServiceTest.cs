
using Castle.Core.Resource;
using FluentAssertions;
using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.Exeptions;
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
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Service.Unit.Tests.CustomerFinancialIs
{
    public class CustomerFinanciallsServiceTest : BusinessIntegrationTest
    {
        private readonly CustomerFinanciallService _sut;
        public CustomerFinanciallsServiceTest()
        {
            _sut = CustomerFinanciallServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Add_add_a_customerFinancial_properly()
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);
            var dto = new AddCustomerFinanciallDtobuilder().Build();

            var actual = _sut.Add(customer.Id, dto);

            var expected = ReadContext.Set<CustomerFinancial>().Single();
            expected.Id.Should().Be(actual);
            expected.Income.Should().Be(dto.Income);
            expected.Property.Should().Be(dto.Property);
            expected.JobType.Should().Be(dto.JobType);
        }

        [Fact]
        public void Add_throw_exeption_when_customer_had_a_financial_information_before()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerfinancial =
                new CustomerFinanciallBuilder()
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerfinancial);
            var dto = new AddCustomerFinanciallDtobuilder().Build();

            var actual = () => _sut.Add(customer.Id, dto);

            actual.Should().ThrowExactly<CustomerAlreadyHaveAFinancialInformation>();
            var expected = ReadContext.Set<CustomerFinancial>().Count();
            expected.Should().Be(1);


        }
        [Theory]
        [InlineData(-1)]
        public void Add_throw_exeption_when_CustomerId_not_found(int InValidUserId)
        {
            var dto = new AddCustomerFinanciallDtobuilder().Build();

            var actual = () => _sut.Add(InValidUserId, dto);

            actual.Should().ThrowExactly<CustomerDoesntExist>();
            var expected = ReadContext.Set<CustomerFinancial>().Count();
            expected.Should().Be(0);

        }
        [Theory]
        [InlineData(-1)]
        public void Add_throw_exeption_when_jobType_is_invalid(int invalidJobType)
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var dto = new AddCustomerFinanciallDtobuilder()
                .WithJobType(invalidJobType)
                .Build();

            var actual = () => _sut.Add(customer.Id, dto);

            actual.Should().ThrowExactly<InvalidJobType>();
            var expected = ReadContext.Set<CustomerFinancial>().Count();
            expected.Should().Be(0);
        }

        [Fact]
        public void Update_Update_a_customer_finaciall_properly()
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
            var dto = new UpdateCustomerFinanciallDto()
            {

                Income = 1,
                JobType = Job.Unemployed,
                Property = 1

            };

            _sut.Update(customer.Id, dto);

            var expected = ReadContext.Set<CustomerFinancial>().Single();
            expected.Income.Should().Be(dto.Income);
            expected.Property.Should().Be(dto.Property);
            expected.JobType.Should().Be(dto.JobType);
        }
        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_when_there_is_no_customerId(int invalidCustomerId)
        {
            var customerFinanciall =
               new CustomerFinanciallBuilder().Build();
            Save(customerFinanciall);
            var dto = new UpdateCustomerFinanciallDto()
            {

                Income = 2,
                JobType = Job.Unemployed,
                Property = 2

            };

            var actual = () => _sut.Update(invalidCustomerId, dto);
            actual.Should().ThrowExactly<CustomerFinancialDoesntExist>();
            var expected = ReadContext.Set<CustomerFinancial>().Single();
            expected.Should().BeEquivalentTo(customerFinanciall);

        }
        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_whenjobType_is_invalid(int invalidJobType)
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerfinancial =
               new CustomerFinanciallBuilder()
               .WithCustomerId(customer.Id)
               .Build();
            Save(customerfinancial);

            var dto = new UpdateCustomerFinanciallDto()
            {

                Income = 1,
                JobType = (Job)invalidJobType,
                Property = 1

            };
            var actual = () => _sut.Update(customer.Id, dto);

            actual.Should().ThrowExactly<InvalidJobType>();
            var expected = ReadContext.Set<CustomerFinancial>().Single();
            expected.Should().BeEquivalentTo(customerfinancial);

        }
    }
}
