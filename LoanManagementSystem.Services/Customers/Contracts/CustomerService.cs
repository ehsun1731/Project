using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;

namespace LoanManagementSystem.Services.Customers.Contracts
{
    public interface CustomerService
    {
       

        Task<int> Add(AddCustomerDto dto);
    }
}
