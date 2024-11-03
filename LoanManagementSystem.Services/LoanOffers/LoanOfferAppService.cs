using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.LoanOffers
{
    public class LoanOfferAppService(
        UnitOfWork unitOfWork,
        LoanOfferRepository loanOfferRepository):LoanOfferService
    {
    }
}
