using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Installments
{
  public  class PayInstallmentDtoBuilder
    {
        private readonly PayInstalmentDto _dto;
        public PayInstallmentDtoBuilder()
        {
            _dto = new PayInstalmentDto()
            {
                PayDate = new DateTime(2022,01,01)
            };
        }
        public PayInstallmentDtoBuilder WithPayDate(DateTime payDate)
        {
            _dto.PayDate = payDate;
            return this;

        }

        public PayInstalmentDto Build()
        {
            return _dto;
        }
    }
}
