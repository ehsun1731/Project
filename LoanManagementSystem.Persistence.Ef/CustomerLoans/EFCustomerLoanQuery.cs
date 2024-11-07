using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanQuery(EfDataContext context) : customerLoanQuery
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
