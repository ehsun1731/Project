using FluentAssertions;
using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Persistence.Ef.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.TestTools.CustomerFinancialIs;
using LoanManagementSystem.TestTools.CustomerLoans;
using LoanManagementSystem.TestTools.Customers;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.Installments;
using LoanManagementSystem.TestTools.LoanOffers;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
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
    public class CustomerLoanQueryTest : BusinessIntegrationTest
    {
        private readonly CustomerLoanQuery _sut;
        public CustomerLoanQueryTest()
        {

            _sut = new EFCustomerLoanQuery(SetupContext);
        }
     


        [Fact]
        public void Get_refunding_and_delayed_report_properly()
        {
            var customer =
               new CustomerBuilder()
               .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithMonthlyAmount(100)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .WithStatus(CustomerLoanStatus.Refunding)
                .Build();
            Save(customerLoan);
            var customerLoanDelayed =
               new CustomerLoanBuilder()
               .WithCustomerId(customer.Id)
               .WithloanOfferId(loanOffer.Id)
               .WithStatus(CustomerLoanStatus.Delayed)
               .Build();
            Save(customerLoanDelayed);
            var instalment = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .WithpaidDate(new DateTime(2022, 01, 01))
                .Build();
            Save(instalment);
            var instalmentnull = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
               .Build();
            Save(instalmentnull);
            var instalmentDelayed = new InstallmentBuilder()
               .WithCustomerLoanId(customerLoanDelayed.Id)
               .Build();
            Save(instalmentDelayed);
            var instalmentdelayed2 = new InstallmentBuilder()
               .WithCustomerLoanId(customerLoanDelayed.Id)
               .WithpaidDate(new DateTime(2022, 01, 01))
               .Build();
            Save(instalmentdelayed2);

            var actual = _sut.GetRefundingAndDelayedReport();

            actual.Should().HaveCount(2);
            actual.Should().Contain(_ =>
            _.CustomerLoanID == customerLoan.Id &&
            _.Status == customerLoan.Status &&
            _.RemainingInstallmentsCount == 1 &&
           _.TotalPaid == 100
            );
            actual.Should().Contain(_ =>
            _.CustomerLoanID == customerLoanDelayed.Id &&
            _.Status == customerLoanDelayed.Status &&
            _.RemainingInstallmentsCount == 1 &&
           _.TotalPaid == 100
            );


        }

        [Fact]
        public void Get_high_risk_customers_report_properly()
        {
            var customer2 =
             new CustomerBuilder()
             .Build();
            Save(customer2);
            var loanOffer2 =
                new LoanOfferBuilder()
                .WithMonthlyAmount(100)
                .Build();
            Save(loanOffer2);
            var customerLoan2 =
                new CustomerLoanBuilder()
                .WithCustomerId(customer2.Id)
                .WithloanOfferId(loanOffer2.Id)
                .Build();
            Save(customerLoan2);
            var instalment3 = new InstallmentBuilder()
                           .WithCustomerLoanId(customerLoan2.Id)
                           .WithIsDelayed(false)
                           .Build();
            Save(instalment3);
            var instalmentn4 = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan2.Id)
                .WithIsDelayed(true)
               .Build();
            Save(instalmentn4);
            var customer =
             new CustomerBuilder()
             .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithMonthlyAmount(100)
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
            var instalmentn2 = new InstallmentBuilder()
                .WithCustomerLoanId(customerLoan.Id)
                .WithIsDelayed(true)
               .Build();
            Save(instalmentn2);

            var actual = _sut.HighRiskCustomersReport();

            actual.Should().HaveCount(1);
            actual.Should().Contain(_ =>
            _.CustomerId == customer.Id &&
            _.CustomerName == customer.Name &&
            _.CustomerLastName == customer.LastName &&
            _.NationalCode == customer.NationalCode &&
            _.PhoneNumber == customer.PhoneNumber &&
            _.Email == customer.Email);
        }

        [Fact]
        public void Get_get_closed_customerLoans_properly()
        {
            var customer2 =
            new CustomerBuilder()
            .Build();
            Save(customer2);
            var loanOffer2 =
                new LoanOfferBuilder()
               .Build();
            Save(loanOffer2);
            var customerLoan2 =
                new CustomerLoanBuilder()
                .WithCustomerId(customer2.Id)
                .WithloanOfferId(loanOffer2.Id)
                .WithStatus(CustomerLoanStatus.Refunding)
                .Build();
            Save(customerLoan2);
            var instalment3 = new InstallmentBuilder()
                            .WithCustomerLoanId(customerLoan2.Id)
                            .WithIsDelayed(true)
                            .Build();
            Save(instalment3);
            var customer =
                      new CustomerBuilder()
                      .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithDurationAsMounth(2)
                .WithMonthlyAmount(100)
                .WithMonthlyAmount(2)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .WithStatus(CustomerLoanStatus.Closed)
                .Build();
            Save(customerLoan);
            var instalment = new InstallmentBuilder()
                            .WithCustomerLoanId(customerLoan.Id)
                            .WithIsDelayed(true)
                            .Build();
            Save(instalment);

            var actual = _sut.ClosedCustomerLoansReport();

            actual.Should().HaveCount(1);
            actual.Should().Contain(_ =>
            _.CustomerLoanID == customerLoan.Id &&
            _.TotalAmount == loanOffer.TotalAmount &&
            _.InstallmentsCount == loanOffer.DurationAsMounth &&
            _.TotalLateFees == 1);
        }

        [Fact]
        public void Get_get_monthly_income_properly()
        {
            var customer =
            new CustomerBuilder()
            .Build();
            Save(customer);
            var loanOffer =
                new LoanOfferBuilder()
                .WithMonthlyAmount(100)
                .Build();
            Save(loanOffer);
            var customerLoan =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan);
            var customerLoan2 =
                new CustomerLoanBuilder()
                .WithCustomerId(customer.Id)
                .WithloanOfferId(loanOffer.Id)
                .Build();
            Save(customerLoan2);
            var instalment = new InstallmentBuilder()
                           .WithCustomerLoanId(customerLoan.Id)
                           .WithpaidDate(new DateTime(2020, 01, 05))
                           .WithIsDelayed(true)
                           .Build();
            Save(instalment);
            var instalment2 = new InstallmentBuilder()
              .WithCustomerLoanId(customerLoan2.Id)
              .WithpaidDate(new DateTime(2020, 2, 8))
              .WithIsDelayed(false)
              .Build();
            Save(instalment2);
            var instalment3 = new InstallmentBuilder()
              .WithCustomerLoanId(customerLoan.Id)
              .WithIsDelayed(true)
              .WithpaidDate(new DateTime(2020, 04, 06))
              .Build();
            Save(instalment3);
            var instalment4 = new InstallmentBuilder()
             .WithCustomerLoanId(customerLoan.Id)
             .WithIsDelayed(true)
             .WithpaidDate(new DateTime(2020, 04, 01))
             .Build();
            Save(instalment4);

            var actual = _sut.MonthlyIncomeReport();

            actual.Should().HaveCount(4);
            actual.Should().Contain(_ =>
            _.YearMonth == new DateTime(2020, 01, 01) &&
            _.TotalInterestIncome == 100 &&
            _.TotalLateFeeIncome == 1 &&
            _.TotalIncome == 101);
            actual.Should().Contain(_ =>
           _.YearMonth == new DateTime(2020, 02, 01) &&
            _.TotalInterestIncome == 100 &&
            _.TotalLateFeeIncome == 1 &&
            _.TotalIncome == 101);
            actual.Should().Contain(_ =>
          _.YearMonth == new DateTime(2020, 03, 01) &&
           _.TotalInterestIncome == 0 &&
           _.TotalLateFeeIncome == 0 &&
           _.TotalIncome == 0);
            actual.Should().Contain(_ =>
         _.YearMonth == new DateTime(2020, 04, 01) &&
          _.TotalInterestIncome == 200 &&
          _.TotalLateFeeIncome == 2 &&
          _.TotalIncome == 202);


        }


        
       
    }
}
