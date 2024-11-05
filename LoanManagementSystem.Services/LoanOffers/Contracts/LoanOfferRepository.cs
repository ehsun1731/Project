using LoanManagementSystem.Entities.LoanOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.LoanOffers.Contracts
{
    public interface LoanOfferRepository
    {
        void Add(LoanOffer loanOffer);
        double getTotalAmountById(int loanOfferId);
        bool IsExist(int loanOfferId);
    }
}
