using FluentAssertions;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Entities.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using LoanManagementSystem.Services.LoanOffers.Contracts.Exeptions;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.LoanOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Service.Unit.Tests.LoanOffers
{
    public class LoanOfferServiceTest : BusinessIntegrationTest
    {
        private readonly LoanOfferService _sut;
        public LoanOfferServiceTest()
        {
            _sut = LoanOfferServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Creat_creat_a_loanOffer_when_type_is_shortTerm_properly()
        {
            var dto =
                new AddLoanOfferDtoBuilder()
                .WithType(LoanType.ShortTerm)
                .WithTotalAmount(1200)
                .WithDurationAsMounth(10)
                .Build();

            var actual = _sut.Add(dto);

            var expected = Context.Set<LoanOffer>().Single();
            expected.Id.Should().Be(actual);
            expected.TotalAmount.Should().Be(dto.TotalAmount);
            expected.DurationAsMounth.Should().Be(dto.DurationAsMounth);
            expected.MounthlyAmount.Should().Be(135);
            expected.MountlyPenalty.Should().Be(2.7);
            expected.AnnualInterestRate.Should().Be(0.15);
        }
        [Fact]
        public void Creat_creat_a_loanOffer_when_type_is_longTerm_properly()
        {
            var dto =
                new AddLoanOfferDtoBuilder()
                .WithType(LoanType.LongTerm)
                .WithTotalAmount(1200)
                .WithDurationAsMounth(100)
                .Build();

            var actual = _sut.Add(dto);

            var expected = Context.Set<LoanOffer>().Single();
            expected.Id.Should().Be(actual);
            expected.TotalAmount.Should().Be(dto.TotalAmount);
            expected.DurationAsMounth.Should().Be(dto.DurationAsMounth);
            expected.MounthlyAmount.Should().Be(32);
            expected.MountlyPenalty.Should().Be(0.64);
            expected.AnnualInterestRate.Should().Be(0.20);
        }

        [Theory]
        [InlineData(13)]
        public void Creat_throw_exeption_when_LoanType_is_shortTerm_but_mounthCount_is_more_than_12(
            double inValidDurationAsMounth)
        {
            var dto =
                new AddLoanOfferDtoBuilder()
                .WithType(LoanType.ShortTerm)
                .WithDurationAsMounth(inValidDurationAsMounth)
                .Build();

            var actual = () => _sut.Add(dto);

            actual.Should().ThrowExactly<InvalidDurationAsMounth>();
            var expected = ReadContext.Set<LoanOffer>().Count();
            expected.Should().Be(0);
        }
        [Theory]
        [InlineData(1)]
        public void Creat_throw_exeption_when_LoanType_is_longtTerm_but_mounthCount_is_less_than_12(
            double inValidDurationAsMounth)
        {
            var dto =
                new AddLoanOfferDtoBuilder()
                .WithType(LoanType.LongTerm)
                .WithDurationAsMounth(inValidDurationAsMounth)
                .Build();

            var actual = () => _sut.Add(dto);

            actual.Should().ThrowExactly<InvalidDurationAsMounth>();
            var expected = ReadContext.Set<LoanOffer>().Count();
            expected.Should().Be(0);
        }
        [Fact]
        public void Creat_calculate_AnnualInterestRate_properly()
        {

            var actual=_sut.CalculateAnnualInterestRate(LoanType.ShortTerm);

            actual.Should().Be(0.15);
        }
        [Fact]
        public void Creat_calculate_MounthlyPenalty_properly()
        {

            var actual = _sut.CalculateMounthlyPenalty(100);

            actual.Should().Be(2);
        }
        [Fact]
        public void Creat_calculate_MountlyAmount_when_durationAsMounth_is_less_than_12_properly()
        {
            double totalAmount = 1200;
            double durationAsMounth = 10;

            var actual = _sut.CalculateMountlyAmount(totalAmount, durationAsMounth);

            actual.Should().Be(135);
        }
        [Fact]
        public void Creat_calculate_MountlyAmount_when_durationAsMounth_is_more_than_12_properly()
        {
            double totalAmount = 1200;
            double durationAsMounth = 100;

            var actual = _sut.CalculateMountlyAmount(totalAmount, durationAsMounth);

            actual.Should().Be(32);
        }


    }
}
