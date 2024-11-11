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
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Services.Installments
{
    public class InstallmentAppService(
        UnitOfWork unitOfWork,
        InstallmentRepository installmentRepository,
        CustomerLoanRepository customerLoanRepository )
        : InstallmentService
    {
        public void AddInstallments(int customerLoanId)
        {
            var dto = customerLoanRepository.AddInstallmentsQuery(customerLoanId);
            if (dto.Status == CustomerLoanStatus.Approved)
            {
                List<Installment> instalments = [];
                for (int i = 1; i < dto.LoanOfferInstallmentsCount + 1; i++)
                {
                    var instalment = new Installment()
                    {
                        CustomerLoanId = customerLoanId,
                        DueDate = dto.CustomerLoanStartDate.AddMonths(i),
                    };
                    instalments
                        .Add(instalment);


                };
                installmentRepository
                .AddRange(instalments);
                unitOfWork
                .Save();

            }
        }

        public DelayedOrRefundingCustomerLoanDto Pay(int installmentId, PayInstalmentDto dto)
        {
            var installment = installmentRepository.FindById(installmentId)
                 ?? throw new InstalmentNotFound();
            installment.PaidDate = dto.PayDate;
            if (installment.PaidDate <= installment.DueDate)
            {
                installment.IsDelayed = false;
            }
            else
            { 
                installment.IsDelayed = true;
            }
            installmentRepository.Update(installment);
            unitOfWork.Save();
            return new DelayedOrRefundingCustomerLoanDto()
            {
                CustomerLoanId = installment.CustomerLoanId,
                IsDelayed = installment.IsDelayed.Value
            };

        }
    }
}
