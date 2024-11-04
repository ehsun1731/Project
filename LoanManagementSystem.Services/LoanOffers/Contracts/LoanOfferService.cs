using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Services.LoanOffers.Contracts
{
    public interface LoanOfferService
    {
        int Add(AddLoanOfferDto dto);
        public double CalculateAnnualInterestRate(LoanType type);
        public double CalculateMountlyAmount(
           double totalAmount,
           double durationAsMounth);
        public double CalculateMounthlyPenalty(double mounthlyAmount);
    }
}
