using FluentAssertions;
using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.Customers.Exeptions;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.TestTools.CustomerFinancialIs;
using LoanManagementSystem.TestTools.CustomerLoans;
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
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Service.Unit.Tests.CustomerLoans
{
    public class CustomerLoanServiceTest : BusinessIntegrationTest
    {
        private readonly CustomerLoanService _sut;
        public CustomerLoanServiceTest()
        {
            _sut = CustomerLoanServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Creat_creat_a_customerLoan_properly()
        {
            var customer = new CustomerBuilder().Build();
            Save(customer);
            var loanOffer = new LoanOfferBuilder().Build();
            Save(loanOffer);

            var actual = _sut.Add(customer.Id, loanOffer.Id);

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
        [Fact]
        public void Update_update_customerLoan_status_if_is_delayed_equals_false_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(30);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_jobtype_equals_employee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .WithJobType(Job.employee)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(50);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_jobtype_equals_selfemployee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .WithJobType(Job.Selfemployed)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(40);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_jobtype_equals_unemployee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .WithJobType(Job.Unemployed)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(30);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_income_is_bewteen_5000000_10000000_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .WithIncome(7000000)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(40);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_income_is_more_than_10000000_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
                .WithIncome(11000000)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(50);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_total_loan_amount_is_less_than_50percent_of_property_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithTotalAmount(1)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
               .WithProperty(100000)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(50);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerLoan_status_if_total_loan_amount_is_between_50percent_and_70percent_of_property_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithTotalAmount(60)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var dto =
                new GetFinanciallCustomerDtoBuilder()
               .WithProperty(100)
                .Build();

            var actual = _sut.Approvment(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(40);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_Update_customerLoan_status_to_Refunding_and_asign_startDate_properly()
        {
            var customerLoan =
                new CustomerLoanBuilder()
                .Build();
            Save(customerLoan);

            var dto = new UpdateStatusRefundCustomerLoanDto()
            {
                StartDate = new DateTime(2020, 01, 01)
            };
            _sut.Refunding(customerLoan.Id,dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.StartDate.Should().Be(dto.StartDate);
            expected.Status.Should().Be(CustomerLoanStatus.Refunding);
        }
        [Fact]
        public void Update_Update_customerLoan_status_to_delayed_properly()

        {
            var customerLoan =
               new CustomerLoanBuilder()
               .Build();
            Save(customerLoan);
            bool isDelayed = true;
            var dto = new UpdateStatusDelayedCustomerLoanDto()
            {
                IsDelayed = true,
                CustomerLoanId = customerLoan.Id
            };

            _sut.Delayed(dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(CustomerLoanStatus.Delayed);

        }


    }
}
