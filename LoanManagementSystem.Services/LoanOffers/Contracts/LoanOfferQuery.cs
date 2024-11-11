using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;

namespace LoanManagementSystem.Services.LoanOffers.Contracts
{
    public  interface LoanOfferQuery
    {
      
        public bool IsExist(int loanOfferId);
       


    }
}
