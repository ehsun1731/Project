using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanRepository(
        EfDataContext context) : CustomerLoanRepository
    {
        public void Add(CustomerLoan customerLoan)
        {
            context
                .Set<CustomerLoan>()
                .Add(customerLoan);
        }

        public RateDTO? Rate(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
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
                           TotalAmount = loanOffer.TotalAmount,
                           IsThereAnyDelayed = customerLoan.Installments.Any(_ => _.IsDelayed == true),
                           DelayedInstalmentsPenalty = customerLoan.Installments.Count(_ => _.IsDelayed == true) * 5,

                       }).FirstOrDefault();

        }


        public AddInstallmentsDto? AddInstallmentsQuery(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select new AddInstallmentsDto()
                    {
                        Status = customerLoan.Status,
                        CustomerLoanStartDate = customerLoan.StartDate.Value,
                        LoanOfferInstallmentsCount = loanOffer.DurationAsMounth

                    }).FirstOrDefault();
        }

        public double? GetTotalPaid(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select
                    loanOffer.MounthlyAmount * customerLoan.Installments.Count(_ =>
                    _.IsDelayed != null) +
                    (loanOffer.MountlyPenalty * customerLoan.Installments.Count(_ =>
                    _.IsDelayed == true))
                    ).FirstOrDefault();
        }
        public double? GetTotaLaPaiment(int customerLoanId)
        {
            return (from customerLoan in context.Set<CustomerLoan>()
                    where customerLoan.Id == customerLoanId
                    join loanOffer in context.Set<LoanOffer>()
                    on customerLoan.LoanOfferId equals loanOffer.Id
                    select
                    (loanOffer.MounthlyAmount * loanOffer.DurationAsMounth)
                    + (loanOffer.MountlyPenalty * customerLoan.Installments.Count(_ =>
                    _.IsDelayed == true))
                    ).FirstOrDefault();

        }

        public CustomerLoan? FindPendingById(int customerloanId)
        {
            return context.Set<CustomerLoan>()
                .FirstOrDefault(_ =>
                _.Id == customerloanId &&
                _.Status == CustomerLoanStatus.Pending);
        }



        public CustomerLoan? FindRefundingOrApprovedOrDelayedById(int customerLoanId)
        {
            return context.Set<CustomerLoan>()
                .FirstOrDefault(_ =>
                _.Id == customerLoanId && (
                  _.Status == CustomerLoanStatus.Approved ||
                _.Status == CustomerLoanStatus.Refunding ||
                _.Status == CustomerLoanStatus.Delayed));
        }

        public CustomerLoan? FindRefundingOrDelayedById(int customerLoanId)
        {
            return context
                .Set<CustomerLoan>()
                .FirstOrDefault(_ =>
                _.Id == customerLoanId && (
                _.Status == CustomerLoanStatus.Refunding ||
                _.Status == CustomerLoanStatus.Delayed));
        }

        public void Update(CustomerLoan customerloan)
        {
            context.Set<CustomerLoan>()
                .Update(customerloan);
        }
    }
}
