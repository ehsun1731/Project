using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.TestTools.CustomerFinancialIs
{
    public class GetFinanciallCustomerDtoBuilder
    {
        private readonly GetFinanciallCustomerDto _dto;
        public GetFinanciallCustomerDtoBuilder()
        {
            _dto = new GetFinanciallCustomerDto()
            {
                Income = 1,
                JobType = Job.Unemployed,
                Property = 1
            };
        }
        public GetFinanciallCustomerDtoBuilder WithIncome(double income)
        {
            _dto.Income = income;
            return this;
        }
        public GetFinanciallCustomerDtoBuilder WithJobType(Job job)
        {
            _dto.JobType = job;
            return this;
        }
        public GetFinanciallCustomerDtoBuilder WithProperty(double property)
        {
            _dto.Property = property;
            return this;
        }
        public GetFinanciallCustomerDto Build()
        {
            return _dto;
        }

    }
}
