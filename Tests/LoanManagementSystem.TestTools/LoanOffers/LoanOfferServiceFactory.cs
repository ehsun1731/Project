using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.LoanOffers;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.LoanOffers
{
    public static class LoanOfferServiceFactory
    {
        public static LoanOfferService CreatService(EfDataContext context)
        {
            var unitOfWork = new EfUnitOfWork(context);
            var loanOfferRepository = new EFLoanOfferRepository(context);
            return new LoanOfferAppService(unitOfWork, loanOfferRepository);
        }
    }
}
