using FluentAssertions;
using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using LoanManagementSystem.Services.Customers.Exeptions;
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
    public class CustomerServiceTests : BusinessIntegrationTest
    {
        private readonly CustomerService _sut;
        public CustomerServiceTests()
        {
            _sut = CustomerServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Creat_creat_a_customer_properly()
        {
            var dto = new AddCustomerDto()
            {
                Name = "ehsan",
                LastName = "karimi",
                Email = "ee@gmail.com",
                NationalCode = "338045",
                PhoneNumber = "91316"

            };


            var actual = _sut.Add(dto);

            var expected = ReadContext.Set<Customer>().Single();
            expected.Id.Should().Be(actual);
        }
        [Fact]
        public void Update_register_a_customer_properly()
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);

            _sut.Register(customer.Id);

            var actual = ReadContext.Set<Customer>().Single();
            actual.IsActive.Should().Be(true);

        }
        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_when_customer_not_found_during_registeration
            (int InValidUserId)
        {
            var customer =
                new CustomerBuilder()
                .WithIsActive(false)
                .Build();
            Save(customer);

            var actual = () => _sut.Register(InValidUserId);

            actual.Should().ThrowExactly<CustomerNotFound>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.IsActive.Should().Be(false);


        }
        [Fact]
        public void Update_throw_exeption_when_customer_information_is_incomplete_email_during_registeration()
        {

            var customer = new Customer()
            {
                LastName = "k",
                Name = "s",
                NationalCode = "s",
                PhoneNumber = "33"


            };
            Save(customer);

            var actual = () => _sut.Register(customer.Id);

            actual.Should().ThrowExactly<IncompleteCustomerInformation>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.IsActive.Should().Be(false);

        }
        [Fact]
        public void Update_throw_exeption_when_customer_information_is_incomplete_phoneNumber_during_registeration()
        {

            var customer = new Customer()
            {
                LastName = "k",
                Name = "s",
                Email="s",
                NationalCode = "s",
            
            };
            Save(customer);

            var actual = () => _sut.Register(customer.Id);

            actual.Should().ThrowExactly<IncompleteCustomerInformation>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.IsActive.Should().Be(false);

        }
        [Fact]
        public void Update_throw_exeption_when_customer_information_is_incomplete_nationalCode_during_registeration()
        {

            var customer = new Customer()
            {
                LastName = "k",
                Name = "s",
                Email = "s",
               PhoneNumber="33"

            };
            Save(customer);

            var actual = () => _sut.Register(customer.Id);

            actual.Should().ThrowExactly<IncompleteCustomerInformation>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.IsActive.Should().Be(false);

        }
        [Fact]
        public void Update_update_a_customer_properly()
        {
            var customer = new CustomerBuilder().WithIsActive(true).Build();
            Save(customer);
            var dto = new UpdateCustomerDtoBuilder().Build();

            _sut.Update(customer.Id, dto);

            var expected = ReadContext.Set<Customer>().Single();
            expected.Name.Should().Be(dto.Name);
            expected.LastName.Should().Be(dto.LastName);
            expected.NationalCode.Should().Be(dto.NationalCode);
            expected.PhoneNumber.Should().Be(dto.PhoneNumber);
            expected.Email.Should().Be(dto.Email);
        }


        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_when_customer_not_found(int InValidUserId)
        {

            var customer = new CustomerBuilder().Build();
            Save(customer);
            var dto = new UpdateCustomerDtoBuilder().Build();

           var actual=()=> _sut.Update(InValidUserId, dto);

            actual.Should().ThrowExactly<CustomerNotFound>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.Should().BeEquivalentTo(customer);

        }

        [Fact]
        public void Update_throw_exeption_when_customer_is_not_registered()
        {
           var customer= new CustomerBuilder().WithIsActive(false).Build();
            Save(customer);
            var dto = new UpdateCustomerDtoBuilder().Build();

            var actual = () => _sut.Update(customer.Id, dto);

            actual.Should().ThrowExactly<CustomerIsNotRegistered>();
            var expected = ReadContext.Set<Customer>().Single();
            expected.Should().BeEquivalentTo(customer);
        }

    }
}
