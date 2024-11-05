using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.TestTools.Infrastructure.DataBaseConfig.Integration;
using LoanManagementSystem.TestTools.Installments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LoanManagementSystem.Service.Unit.Tests.Installments
{
    public  class InstallmetServiceTest:BusinessIntegrationTest
    {
        private readonly InstallmentService _sut;
        public InstallmetServiceTest()
        {
            _sut = InstallmentServiceFactory.CreatService(SetupContext);
        }

        [Fact]
        public void Update_pay_a_instalments_properly()
        {
            
           
        }

    }
}
