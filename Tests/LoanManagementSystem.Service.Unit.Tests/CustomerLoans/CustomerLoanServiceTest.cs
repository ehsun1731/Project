using FluentAssertions;
using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.Customers.Exeptions;
using LoanManagementSystem.TestTools.CustomerLoan;
using LoanManagementSystem.TestTools.Customers;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.LoanOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Service.Unit.Tests.CustomerLoans
{
    public class CustomerLoanServiceTest:BusinessIntegrationTest
    {
        private readonly CustomerLoanService _sut;
        public CustomerLoanServiceTest()
        {
          _sut=  CustomerLoanServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Creat_creat_a_customerLoan_properly()
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);
            var loanOffer = new LoanOfferBuilder().Build();
            Save(loanOffer);
         
            var actual = _sut.Add(customer.Id,loanOffer.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Id.Should().Be(actual);
            expected.CustomerId.Should().Be(customer.Id);
            expected.LoanOfferId.Should().Be(loanOffer.Id);
            expected.Installments.Should().HaveCount(0);
            expected.Status.Should().Be(CustomerLoanStatus.Pending);
            expected.StartDate.Should().Be(null);

        }
        [Theory]
        [InlineData(-1)]
        public void Creat_throw_exeption_when_customer_id_doesnt_found(int invalidCustomerId)
        {
            var loanOffer = new LoanOfferBuilder().Build();
            Save(loanOffer);

            var actual = () => -_sut.Add(invalidCustomerId, loanOffer.Id);

            actual.Should().ThrowExactly<CustomerNotFound>();
            var expected = ReadContext.Set<CustomerLoan>().Any();
            expected.Should().Be(false);
        }
        [Theory]
        [InlineData(-1)]
        public void Creat_throw_exeption_when_LoanOffer_id_doesnt_found(int invalidLoanOfferId)
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);

            var actual = () => -_sut.Add(customer.Id, invalidLoanOfferId);

            actual.Should().ThrowExactly<LoanOfferNotFound>();
            var expected = ReadContext.Set<CustomerLoan>().Any();
            expected.Should().Be(false);
        }
    }
}
