using FluentAssertions;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Persistence.Ef.LoanOffers;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.LoanOffers;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;

namespace LoanManagementSystem.Service.Unit.Tests.LoanOffers
{
  public  class LoanOfferQueryTest:BusinessIntegrationTest
    {
        private readonly LoanOfferQuery _sut;
        public LoanOfferQueryTest()
        {
            _sut = new EFLoanOfferQuery(SetupContext);
        }

        [Fact]
        public void Get_make_sure_loan_offer_does_exist()
        {
            var loanOffer = new LoanOfferBuilder()
                .Build();
            Save(loanOffer);

            var actual=_sut.IsExist(loanOffer.Id);

            var expected = ReadContext.Set<LoanOffer>();
            expected.Should().HaveCount(1);
            actual.Should().Be(true);
        }
     
    }
}
