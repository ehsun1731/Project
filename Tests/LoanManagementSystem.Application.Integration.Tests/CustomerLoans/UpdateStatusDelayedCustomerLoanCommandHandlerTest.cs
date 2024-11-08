using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusDelayedCustomerloanHandler.Contracts.Commands;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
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
    public class UpdateStatusDelayedCustomerLoanCommandHandlerTest: BusinessIntegrationTest
    {
        private readonly UpdateStatusDelayedCustomerLoanHandler _sut;
        private readonly Mock<InstallmentService> _installmentService;
        private readonly Mock<CustomerLoanService> _customerLoanService;
        public UpdateStatusDelayedCustomerLoanCommandHandlerTest()
        {
            _installmentService = new Mock<InstallmentService>();
            _customerLoanService = new Mock<CustomerLoanService>();
            var unitOfWork = new EfUnitOfWork(SetupContext);
            _sut = new UpdateStatusDelayedCustomerLoanCommandHandler(
                unitOfWork,
                _installmentService.Object,
                _customerLoanService.Object);

        }

       [Fact]
        public void Update_Update_status_of_customerLoan_to_Delayed_properly()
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
            var installment =
               new InstallmentBuilder()
               .WithDueDate(new DateTime(2020, 02, 01))
               .WithCustomerLoanId(customerLoan.Id)
               .Build();
            Save(installment);
            var DTO = new UpdateStatusDelayedCustomerLoanDto()
            {
                CustomerLoanId =customerLoan.Id,
                IsDelayed = true
            };
            var command = new UpdateStatusDelayedCustomerLoanCommand()
            {
                PayDate=new DateTime(2020,01,01)
            };
            _installmentService
                .Setup(_ => 
                _.Pay(installment.Id,
                It.Is<PayInstalmentDto>(dto =>
                dto.PayDate == command.PayDate))).Returns( DTO);
            _customerLoanService
                .Setup(_ => _.Delayed(DTO));


            _sut.hanlder(installment.Id,command);

            _installmentService
                .Verify(_ =>
                _.Pay(installment.Id,
                It.Is<PayInstalmentDto>(dto =>
                dto.PayDate == command.PayDate)));
            _customerLoanService
                .Verify(_ => _.Delayed(DTO));
        }

    }
}
