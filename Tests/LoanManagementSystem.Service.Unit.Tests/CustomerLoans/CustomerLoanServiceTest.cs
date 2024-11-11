using FluentAssertions;
using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using LoanManagementSystem.Entities.Installments;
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
using LoanManagementSystem.TestTools.Installments;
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
        public void Get_rate_if_is_delayed_equals_false_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(30);

        }
        [Fact]
        public void Get_rate_if_jobtype_equals_employee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithJobType(Job.employee)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            actual.Should().Be(50);

        }
        [Fact]
        public void Get_rate_if_jobtype_equals_selfemployee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithJobType(Job.Selfemployed)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(40);

        }
        [Fact]
        public void Get_rate_jobtype_equals_unemployee_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithJobType(Job.Unemployed)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(30);

        }
        [Fact]
        public void Get_rate_if_income_is_bewteen_5000000_10000000_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithIncome(7000000)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(40);

        }
        [Fact]
        public void Get_rate_if_income_is_more_than_10000000_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithIncome(11000000)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(50);

        }
        [Fact]
        public void Get_rate_if_total_loan_amount_is_less_than_50percent_of_property_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithCustomerId(customer.Id)
                .WithProperty(100000)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(50);

        }
        [Fact]
        public void Get_rate_if_total_loan_amount_is_between_50percent_and_70percent_of_property_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithProperty(100)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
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
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(insttalment);

            var actual = _sut.Rate(customerLoan.Id);

            actual.Should().Be(40);

        }
        [Fact]
        public void Update_Update_customerLoan_status_to_Aprove_and_asign_startDate_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithJobType(Job.employee)
                .WithIncome(11000000)
                .WithProperty(10000000)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
            var loanOffer =
                new LoanOfferBuilder()

                .WithTotalAmount(1)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .WithStatus(CustomerLoanStatus.Pending)
                .Build();
            Save(customerLoan);
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .WithIsDelayed(false)
                .Build();
            Save(insttalment);

            var dto = new UpdateStatusApproveCustomerLoanDto()
            {
                StartDate = new DateTime(2020, 01, 01)
            };

            _sut.Approvment(customerLoan.Id, dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.StartDate.Should().Be(dto.StartDate);
            expected.Status.Should().Be(CustomerLoanStatus.Approved);
        }
        [Fact]
        public void Update_Update_customerLoan_status_to_reject_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var customerFinanciall =
                new CustomerFinanciallBuilder()
                .WithJobType(Job.Unemployed)
                .WithIncome(1)
                .WithProperty(1)
                .WithCustomerId(customer.Id)
                .Build();
            Save(customerFinanciall);
            var loanOffer =
                new LoanOfferBuilder()
                .WithTotalAmount(100000)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .WithStatus(CustomerLoanStatus.Pending)
                .WithStartDate(null)
                .Build();
            Save(customerLoan);
            var insttalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .WithIsDelayed(false)
                .Build();
            Save(insttalment);

            var dto = new UpdateStatusApproveCustomerLoanDto()
            {
                StartDate = new DateTime(2020, 01, 01)
            };

            _sut.Approvment(customerLoan.Id, dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.StartDate.Should().Be(null);
            expected.Status.Should().Be(CustomerLoanStatus.Rejected);
        }
        [Fact]
        public void Update_update_customerloan_to_refunding_properly()
        {
            var customerLoan =
                new CustomerLoanBuilder()
                .WithStatus(CustomerLoanStatus.Approved)
                .Build();
            Save(customerLoan);
            var dto = new DelayedOrRefundingCustomerLoanDto()
            {
                IsDelayed = false,
                CustomerLoanId = customerLoan.Id


            };

          _sut.RefundingOrDelay(dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(CustomerLoanStatus.Refunding);

        }

        [Theory]
        [InlineData(-1)]
        public void Update_throw_expetion_during_refunding_when_customerLoan_not_found(int invalidCustomerLoanId)
        {
            var customerLoan =
                new CustomerLoanBuilder()
                .Build();
            Save(customerLoan);
            var dto = new DelayedOrRefundingCustomerLoanDto()
            {
                IsDelayed = false,
                CustomerLoanId=invalidCustomerLoanId
                
                
            };

            var actual = () => _sut.RefundingOrDelay( dto);

            actual.Should().ThrowExactly<CustomerLoanNotFound>();
            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(customerLoan.Status);
        }



        [Fact]
        public void Update_Update_customerLoan_status_to_delayed_properly()

        {
            var customerLoan =
               new CustomerLoanBuilder()
               .WithStatus(CustomerLoanStatus.Refunding)
               .Build();
            Save(customerLoan);
            var dto = new DelayedOrRefundingCustomerLoanDto()
            {
                IsDelayed = true,
                CustomerLoanId = customerLoan.Id
            };

            _sut.RefundingOrDelay(dto);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(CustomerLoanStatus.Delayed);

        }
        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_during_update_status_to_delayed_when_coustomerLoan_not_found_properly(int invalidCustomerLoanId)
        {
            var customerLoan =
               new CustomerLoanBuilder()
               .Build();
            Save(customerLoan); var dto = new DelayedOrRefundingCustomerLoanDto()
            {
                IsDelayed = true,
                CustomerLoanId = invalidCustomerLoanId
            };

            var actual = () => _sut.RefundingOrDelay(dto);

            actual.Should().ThrowExactly<CustomerLoanNotFound>();
            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(customerLoan.Status);

        }
       
        [Fact]
        public void Update_update_customerLoan_status_close_properly()
        {
            var customerLoan =
              new CustomerLoanBuilder()
              .WithStatus(CustomerLoanStatus.Refunding)
              .Build();
            Save(customerLoan);

            _sut.Close(customerLoan.Id);

            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(CustomerLoanStatus.Closed);

        }
        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_when_customerloan_not_found_during_update_customerLoan_status_close_properly(int invalidCustomerLoanId)
        {
            var customerLoan =
              new CustomerLoanBuilder()
              .Build();
            Save(customerLoan);

            var actual = () => _sut.Close(invalidCustomerLoanId);

            actual.Should().ThrowExactly<CustomerLoanNotFound>();
            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(customerLoan.Status);

        }
        [Fact]
        public void Update_throw_exeption_when_AccountNotSettled_update_customerLoan_status_close_properly()
        {
            var loanOffer =
               new LoanOfferBuilder()
               .WithTotalAmount(10000000000)
               .Build();
            Save(loanOffer);
            var customerLoan =
              new CustomerLoanBuilder()
              .WithloanOfferId(loanOffer.Id)
              .Build();
            Save(customerLoan);

            var actual = () => _sut.Close(customerLoan.Id);

            actual.Should().ThrowExactly<AccountNotSettled>();
            var expected = ReadContext.Set<CustomerLoan>().Single();
            expected.Status.Should().Be(customerLoan.Status);

        }

        [Fact]
        public void Get_does_close_true_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithMonthlyAmount(1000)
                .WithDurationAsMounth(2)
                .WithMonthlyAmount(500)
                .WithMountlyPenalty(50)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var instalment = new InstallmentBuilder()
                            .WithCustomerLoanId(customerLoan.Id)
                            .WithIsDelayed(true)
                            .Build();
            Save(instalment);
            var instalment2 = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .WithIsDelayed(false)
               .Build();
            Save(instalment2);

            var actual = _sut.DoesClose(customerLoan.Id);

            actual.Should().Be(true);

        }
        [Fact]
        public void Get_does_close_false_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithMonthlyAmount(1000)
                .WithDurationAsMounth(2)
                .WithMonthlyAmount(500)
                .WithMountlyPenalty(50)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var instalment = new InstallmentBuilder()
                            .WithCustomerLoanId(customerLoan.Id)
                            .WithIsDelayed(true)
                            .Build();


            var actual = _sut.DoesClose(customerLoan.Id);

            actual.Should().Be(false);

        }


    }
}
