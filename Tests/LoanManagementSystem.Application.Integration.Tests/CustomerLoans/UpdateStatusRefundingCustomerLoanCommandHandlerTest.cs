using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateCustomerloan.Contracts.DTOs;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.TestTools.CustomerFinancialIs;
using LoanManagementSystem.TestTools.CustomerLoans;
using LoanManagementSystem.TestTools.Customers;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.Installments;
using LoanManagementSystem.TestTools.LoanOffers;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LoanManagementSystem.Application.Integration.Tests.CustomerLoans
{
    public class UpdateStatusRefundingCustomerLoanCommandHandlerTest : BusinessIntegrationTest
    {
        private readonly UpdateStatusRefundingCustomerloanHandler _sut;
        private readonly Mock<InstallmentService> _installmentService;
        private readonly Mock<CustomerLoanService> _customerLoanService;
        public UpdateStatusRefundingCustomerLoanCommandHandlerTest()
        {
            _installmentService = new Mock<InstallmentService>();
            _customerLoanService = new Mock<CustomerLoanService>();
            var unitOfWork = new EfUnitOfWork(SetupContext);
            _sut = new UpdateStatusRefundingCustomerLoanCommandHandler(
                unitOfWork,
                _installmentService.Object,
                _customerLoanService.Object);

        }

        [Fact]
        public void Update_update_status_refunding_customerLoanProperly()
        {
            var command = new UpdateStatusRefundingCustomerLoanCommand()
            {
                StartDate=new DateTime(2020,02,02)

            };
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
            var installment =
               new InstallmentBuilder()
               .WithDueDate(new DateTime(2020, 02, 01))
               .WithCustomerLoanId(customerLoan.Id)
               .Build();

            _customerLoanService.Setup(_ =>
            _.Refunding(customerLoan.Id,
            It.Is<UpdateStatusRefundCustomerLoanDto>(dto =>
            dto.StartDate == command.StartDate)));
            _installmentService.Setup(_ =>
            _.AddRange(customerLoan.Id));


            _sut.Handler(customerLoan.Id,command);

            _customerLoanService.Verify(_ =>
            _.Refunding(customerLoan.Id,
            It.Is<UpdateStatusRefundCustomerLoanDto>(dto =>
            dto.StartDate == command.StartDate)));
            _installmentService.Verify(_ =>
            _.AddRange(customerLoan.Id));



        }





    }
}
