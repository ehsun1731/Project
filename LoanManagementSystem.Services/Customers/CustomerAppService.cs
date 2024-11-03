using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Customers
{
    public class CustomerAppService(
        UnitOfWork unitOfWork,
        CustomerRepository customerRepository
        ) : CustomerService
    {
        public async Task<int> Add(AddCustomerDto dto)
        {
            return 2;  
        }
    }
}
