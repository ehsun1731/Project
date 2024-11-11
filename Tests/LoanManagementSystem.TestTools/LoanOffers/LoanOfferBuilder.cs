using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Entities.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.TestTools.LoanOffers
{
    public class LoanOfferBuilder
    {
        private readonly LoanOffer _loanOffer;

        public LoanOfferBuilder()
        {
            _loanOffer = new LoanOffer()
            {
                AnnualInterestRate=1,
                DurationAsMounth=1,
                MounthlyAmount=1,
                MountlyPenalty=1,
                TotalAmount=100000000,
                Type=LoanType.ShortTerm

            };
        }
        public LoanOfferBuilder WithMountlyPenalty(double monthlyPenalty)
        {
            _loanOffer.MountlyPenalty = monthlyPenalty;
            return this;
        }
        public LoanOfferBuilder WithTotalAmount(double totalAmount)
        {
            _loanOffer.TotalAmount = totalAmount;
            return this;
        }
        public LoanOfferBuilder WithDurationAsMounth(double durationAsMounth)
        {
            _loanOffer.DurationAsMounth = durationAsMounth;
            return this;
        }
        public LoanOfferBuilder WithMonthlyAmount(double? monthlyAmount)
        {
            _loanOffer.MounthlyAmount = monthlyAmount.Value;
            return this;
        }


        public LoanOffer Build()
        {
            return _loanOffer;
        }
    }
}
