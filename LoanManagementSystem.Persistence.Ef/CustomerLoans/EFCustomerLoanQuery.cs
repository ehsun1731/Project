using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanQuery(EfDataContext context) : CustomerLoanQuery
    {
        public GetCustomerLoanStartDateAndLoanOfferIdDto? GetCustomerLoanStartDateAndLoanOfferId(int customerLoanId)
        {
            return context
                  .Set<CustomerLoan>()
                  .Where(_ => _.Id == customerLoanId)
                  .Select(_ => new GetCustomerLoanStartDateAndLoanOfferIdDto
                  {
                      StartDate=_.StartDate,
                      LoanOfferId=_.LoanOfferId

                  }).FirstOrDefault();
        }
        public double Rate(int customerLoanId)
        {
            var dto = (from customerLoan in context.Set<CustomerLoan>()
                       where customerLoan.Id == customerLoanId
                       join customerFinancial in context.Set<CustomerFinancial>()
                       on customerLoan.CustomerId equals customerFinancial.CustomerId
                       join loanOffer in context.Set<LoanOffer>()
                       on customerLoan.LoanOfferId equals loanOffer.Id
                    

                       select new RateDTO()
                       {
                           Property = customerFinancial.Property,
                           Income = customerFinancial.Income,
                           Job = customerFinancial.JobType,
                           TotalAmount =loanOffer.TotalAmount,
                           IsThereAnyDelayed = customerLoan.Installments.Any(_ => _.IsDelayed == true),
                           DelayedInstalmentsPenalty = customerLoan.Installments.Count(_ => _.IsDelayed == true) * 5,

                       }).FirstOrDefault();

            double propertyRate = 0;
            double incomeRate = 0;
            double jobRate = 0;
            double totalRate = 0;

            if (dto.Job == Job.employee)
                jobRate = 20;
            else if (dto.Job == Job.Selfemployed)
                jobRate = 10;
            if (dto.Income >= 10000000)
                incomeRate = 20;
            else if (5000000 < dto.Income && dto.Income < 10000000)
                incomeRate = 10;
            if (dto.TotalAmount < dto.Property * 0.2)
                propertyRate = 20;
            if (dto.Property * 0.5 < dto.TotalAmount && dto.TotalAmount < dto.Property * 0.7)
                propertyRate = 10;
            totalRate = propertyRate + incomeRate + jobRate;
            if (dto.IsThereAnyDelayed == false)
                totalRate += 30;
            totalRate -= dto.DelayedInstalmentsPenalty;

            return totalRate;
        }

        private double GetTotalPaid(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()

                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select loanOffer.MounthlyAmount * customerLoan.Installments.Count(_ => _.IsDelayed != null)
                    ).FirstOrDefault();
        }
        private double GetTotaLaPaiment(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id==customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select (loanOffer.AnnualInterestRate * loanOffer.TotalAmount)
                    + (loanOffer.MounthlyAmount * loanOffer.DurationAsMounth)
                    + (loanOffer.MountlyPenalty * customerLoan.Installments.Count(_ => _.IsDelayed == true))
                    ).FirstOrDefault();
                    
           
        }

        public bool IsClose(int customerLoanId)
        {
            if (GetTotaLaPaiment(customerLoanId) == GetTotalPaid(customerLoanId))
                return true;
            else
                return false;
        }

    }
}
