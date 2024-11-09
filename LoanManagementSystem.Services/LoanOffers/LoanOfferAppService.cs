using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using LoanManagementSystem.Services.LoanOffers.Contracts.Exeptions;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Services.LoanOffers
{
    public class LoanOfferAppService(
        UnitOfWork unitOfWork,
        LoanOfferRepository loanOfferRepository) : LoanOfferService
    {



        public int Add(AddLoanOfferDto dto)
        {
            if (dto.DurationAsMounth == 0 || dto.TotalAmount == 0|| !Enum.IsDefined(typeof(LoanType), dto.Type))
                throw new InvalidInformation();
            if (dto.Type == LoanType.ShortTerm && dto.DurationAsMounth > 12)
                throw new InvalidDurationAsMounth();
            if (dto.Type == LoanType.LongTerm && dto.DurationAsMounth <= 12)
                throw new InvalidDurationAsMounth();
            var loanOffer = new LoanOffer()
            {
                Type = dto.Type,
                DurationAsMounth = dto.DurationAsMounth,
                TotalAmount = dto.TotalAmount,
                MounthlyAmount = CalculateMountlyAmount(dto.TotalAmount, dto.DurationAsMounth),
                AnnualInterestRate = CalculateAnnualInterestRate(dto.Type),
                MountlyPenalty = CalculateMounthlyPenalty(
                    CalculateMountlyAmount(
                    dto.TotalAmount,
                dto.DurationAsMounth))
            };

            loanOfferRepository.Add(loanOffer);
            unitOfWork.Save();
            return loanOffer.Id;
        }
        private double CalculateAnnualInterestRate(LoanType type)
        {
            if (type == LoanType.ShortTerm)
                return 0.15;
            else
                return 0.20;
        }
        private double CalculateMountlyAmount(
            double totalAmount,
            double durationAsMounth)
        {
            if (durationAsMounth <= 12)
            {
                return ((0.15 / 12) * totalAmount) + (totalAmount / durationAsMounth);
            }
            else
            {
                return ((0.20 / 12) * totalAmount) + (totalAmount / durationAsMounth);
            }

        }
        private double CalculateMounthlyPenalty(double mounthlyAmount)
        {
            return (0.02 * mounthlyAmount);
        }
    }
}
