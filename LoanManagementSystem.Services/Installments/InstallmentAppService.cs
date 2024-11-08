using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.Exeptions;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Installments
{
    public class InstallmentAppService(
        UnitOfWork unitOfWork,
        InstallmentRepository installmentRepository,
        LoanOfferQuery loanOfferQuery,
        CustomerLoanQuery customerLoanQuery) 
        : InstallmentService
    {
        public void AddRange(int customerLoanId)
        {
            var customerLoan = customerLoanQuery
                .GetCustomerLoanStartDateAndLoanOfferId(customerLoanId)
                ?? throw new ThereIsNoReport();

            var durationAsMounth = loanOfferQuery
                .GetDurationAsMounth(customerLoan.LoanOfferId);
                
            var startDate = customerLoan.StartDate;
            
            List<Installment> instalments = [];
            for (int i=1; i<durationAsMounth+1; i++)
            {
                var instalment = new Installment()
                {
                    CustomerLoanId = customerLoanId,
                    DueDate = startDate!.Value
                    .AddMonths(i),
                };
                instalments
                    .Add(instalment);
                

            };
                installmentRepository
                .AddRange(instalments);
                unitOfWork
                .Save();

            
        }

        public UpdateStatusDelayedCustomerLoanDto Pay(int installmentId, PayInstalmentDto dto)
        {
            var installment = installmentRepository.FindById(installmentId)
                 ?? throw new InstalmentNotFound();
            installment.PaidDate = dto.PayDate;
            if (installment.PaidDate <= installment.DueDate)
                installment.IsDelayed = false;
            else
            { installment.IsDelayed = true; }
            installmentRepository.Update(installment);
            unitOfWork.Save();
            return new UpdateStatusDelayedCustomerLoanDto()
            {
                CustomerLoanId = installment.CustomerLoanId,
                IsDelayed = installment.IsDelayed.Value
            };

        }
    }
}
