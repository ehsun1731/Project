using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.TestTools.LoanOffers
{
    public class AddLoanOfferDtoBuilder
    {
        private readonly AddLoanOfferDto _dto;

        public AddLoanOfferDtoBuilder()
        {
            _dto = new AddLoanOfferDto()
            {

                DurationAsMounth = 1,
                TotalAmount = 1000,
                Type = LoanType.ShortTerm

            };
        }

        public AddLoanOfferDtoBuilder WithDurationAsMounth(double durationAsMounth)
        {
            _dto.DurationAsMounth = durationAsMounth;
            return this;
        }
        public AddLoanOfferDtoBuilder WithType(int type)
        {
            _dto.Type = (LoanType)type; 
            return this;
        }
        public AddLoanOfferDtoBuilder WithType(LoanType type)
        {
            _dto.Type = type;
            return this;
        }
        public AddLoanOfferDtoBuilder WithTotalAmount(double totalAmount)
        {
            _dto.TotalAmount = totalAmount;
            return this;
        }

        public AddLoanOfferDto Build()
        {
            return _dto;
        }
    }
}
