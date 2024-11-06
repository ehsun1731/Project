using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.LoanOffers
{
    public class EFLoanOfferQuery(EfDataContext context) : LoanOfferQuery
    {
        public double GetDurationAsMounth(int loanOfferId)
        {
            return context.Set<LoanOffer>().Select(_ => _.DurationAsMounth).FirstOrDefault();
        }
    }
}
