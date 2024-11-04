using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Customers
{
    public class UpdateCustomerDtoBuilder
    {
        private readonly UpdateCustomerDto _dto;

        public UpdateCustomerDtoBuilder()
        {
            _dto = new UpdateCustomerDto
            {
                LastName = "karimi",
                Name = "ehsan",
                Email = "e@gmail.com",
                NationalCode = "33",
                PhoneNumber = "55",

            };        
        }
        public UpdateCustomerDto Build()
        {
            return _dto;
        }

    }
}
