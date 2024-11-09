using FluentAssertions;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Entities.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts.DTOs;
using LoanManagementSystem.Services.LoanOffers.Contracts.Exeptions;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.LoanOffers;
using Microsoft.AspNetCore.Components.Web;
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
        [Theory]
        [InlineData(0)]
        public void Creat_throw_exeption_when_enumtype_is_out_of_range(int invalidEnumType)
        {
            var dto =
               new AddLoanOfferDtoBuilder()
               .WithType(invalidEnumType)
               .Build();

            var actual = () => _sut.Add(dto);

            actual.Should().ThrowExactly<InvalidInformation>();
            var expected = ReadContext.Set<LoanOffer>().Count();
            expected.Should().Be(0);

        }
        [Theory]
        [InlineData(0)]
        public void Creat_throw_exeption_when_DurationAsMonth_is_0(double invalidDurationAsMonth)
        {
            var dto =
                new AddLoanOfferDtoBuilder()
             .WithDurationAsMounth(invalidDurationAsMonth)
                .Build();

            var actual = () => _sut.Add(dto);

            actual.Should().ThrowExactly<InvalidInformation>();
            var expected = ReadContext.Set<LoanOffer>().Count();
            expected.Should().Be(0);

        }

        [Theory]
        [InlineData(0)]
        public void Creat_throw_exeption_when_totalAmount_is_0(double invalidTotalAmount)
        {
            var dto =
                new AddLoanOfferDtoBuilder()
               .WithTotalAmount(invalidTotalAmount)
                .Build();

            var actual = () => _sut.Add(dto);

            actual.Should().ThrowExactly<InvalidInformation>();
            var expected = ReadContext.Set<LoanOffer>().Count();
            expected.Should().Be(0);

        }



    }


}

