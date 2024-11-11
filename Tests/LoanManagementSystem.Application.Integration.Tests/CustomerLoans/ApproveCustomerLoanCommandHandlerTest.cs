
using LoanManagementSystem.Application.CustomerLoans.Handlers.ApproveCustomerloan.Contracts.Commands;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan;
using LoanManagementSystem.Application.CustomerLoans.Handlers.UpdateStatusApproveCustomerloan.Contracts;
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
    public class ApproveCustomerLoanCommandHandlerTest : BusinessIntegrationTest
    {
        private readonly ApproveCustomerloanHandler _sut ;
        private readonly Mock<InstallmentService> _installmentService;
        private readonly Mock<CustomerLoanService> _customerLoanService;
        public ApproveCustomerLoanCommandHandlerTest()
        {
            _installmentService = new Mock<InstallmentService>();
            _customerLoanService = new Mock<CustomerLoanService>();
            var unitOfWork = new EfUnitOfWork(SetupContext);
            _sut = new ApproveCustomerloanCommandhandler(
                unitOfWork,
                _customerLoanService.Object,
                _installmentService.Object);

        }

        [Fact]
        public void Update_update_status_Approve_customerLoan_and_creat_installments_Properly()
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
            var command = new ApproveCustomerLoanCommand()
            {
                StartDate = new DateTime(2020, 02, 02)

            };

            _customerLoanService.Setup(_ =>
            _.Approvment(customerLoan.Id,
            It.Is<UpdateStatusApproveCustomerLoanDto>(dto =>
            dto.StartDate == command.StartDate)));
            _installmentService.Setup(_ =>
            _.AddInstallments(customerLoan.Id));


            _sut.Handler(customerLoan.Id,command);

            _customerLoanService.Verify(_ =>
            _.Approvment(customerLoan.Id,
            It.Is<UpdateStatusApproveCustomerLoanDto>(dto =>
            dto.StartDate == command.StartDate)));
            _installmentService.Verify(_ =>
            _.AddInstallments(customerLoan.Id));



        }





    }
}
