using LoanManagementSystem.Services.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.LoanOffers
{
    public class EFLoanOfferRepository(
        EfDataContext context):LoanOfferRepository
    {
    }
}
