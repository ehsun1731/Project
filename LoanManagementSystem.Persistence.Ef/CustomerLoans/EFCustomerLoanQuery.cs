using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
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
    }
}
