using FluentAssertions;
using FluentAssertions.Extensions;
using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.Installments.Contracts.Exeptions;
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

namespace LoanManagementSystem.Service.Unit.Tests.Installments
{
    public class InstallmetServiceTest : BusinessIntegrationTest
    {
        private readonly InstallmentService _sut;
        public InstallmetServiceTest()
        {
            _sut = InstallmentServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Creat_add_customer_loan_installments_properly()
        {
            var customer =
                new CustomerBuilder()
                .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithDurationAsMounth(2)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .WithStartDate(new DateTime(2022, 01, 01))
                .WithStatus(CustomerLoanStatus.Approved)
                .Build();
            Save(customerLoan);

            _sut.AddInstallments(customerLoan.Id);

            var expectedList = ReadContext.Set<Installment>().ToList();
            expectedList.Count().Should().Be(2);
            expectedList.Should().Contain(_ => _.DueDate == new DateTime(2022, 02, 01) && _.CustomerLoanId == customerLoan.Id);
            expectedList.Should().Contain(_ => _.DueDate == new DateTime(2022, 03, 01) && _.CustomerLoanId == customerLoan.Id);



        }

        [Fact]
        public void Update_pay_a_instalment_ontime_properly()
        {
            var dto =
                new PayInstallmentDtoBuilder()
                .WithPayDate(new DateTime(2020, 01, 01))
                .Build();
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
            var installment =
                new InstallmentBuilder()
                .WithDueDate(new DateTime(2020, 01, 01))
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(installment);

            var actual = _sut.Pay(installment.Id, dto);

            actual.IsDelayed.Should().Be(false);
            var expected = ReadContext.Set<Installment>().Single();
            expected.IsDelayed.Should().Be(false);
            expected.PaidDate.Should().Be(dto.PayDate);

        }

        [Fact]
        public void Update_pay_a_instalment_Delayedly_properly()
        {
            var dto =
                new PayInstallmentDtoBuilder()
                .WithPayDate(new DateTime(2020, 01, 02))
                .Build();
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
            var installment =
                new InstallmentBuilder()
                .WithDueDate(new DateTime(2020, 01, 01))
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(installment);

            var actual = _sut.Pay(installment.Id, dto);

            actual.IsDelayed.Should().Be(true);
            var expected = ReadContext.Set<Installment>().Single();
            expected.IsDelayed.Should().Be(true);
            expected.PaidDate.Should().Be(dto.PayDate);

        }

        [Theory]
        [InlineData(-1)]
        public void Update_throw_exeption_during_pay_when_installment_not_found(int invalidInstallmentId)
        {
            var dto =
                new PayInstallmentDtoBuilder()
                 .Build();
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
            var installment =
                new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .Build();
            Save(installment);

            var actual = () => _sut.Pay(invalidInstallmentId,dto);

            actual.Should().ThrowExactly<InstalmentNotFound>();
            var expected = ReadContext.Set<Installment>().Single();
            expected.IsDelayed.Should().Be(installment.IsDelayed);
        }

    }
}
