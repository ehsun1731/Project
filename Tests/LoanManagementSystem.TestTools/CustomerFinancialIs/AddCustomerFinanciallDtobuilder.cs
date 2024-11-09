using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.TestTools.CustomerFinancialIs
{
    public class AddCustomerFinanciallDtobuilder
    {
        private readonly AddCustomerFinanciallDto _dto;

        public AddCustomerFinanciallDtobuilder()
        {
            _dto= new AddCustomerFinanciallDto()
            {
                Income = 3,
                JobType = Job.Unemployed,
                Property = 3
            };
        }
        public AddCustomerFinanciallDtobuilder WithJobType(int jobType)
        {

            _dto.JobType = (Job)jobType;
            return this;
        }

        public AddCustomerFinanciallDto Build()
        {
            return _dto;
        }


    }
}
