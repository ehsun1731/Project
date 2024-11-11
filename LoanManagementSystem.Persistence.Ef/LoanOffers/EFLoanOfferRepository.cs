using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.LoanOffers
{
    public class EFLoanOfferRepository(
        EfDataContext context) : LoanOfferRepository
    {
        public void Add(LoanOffer loanOffer)
        {
            context
                .Set<LoanOffer>()
                .Add(loanOffer);
        }


        public bool IsExist(int loanOfferId)
        {
            return context
                .Set<LoanOffer>()
                .Any(_ => _.Id == loanOfferId);
        }



    }
}
