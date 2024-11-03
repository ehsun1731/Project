using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoanManagementSystem.Service.Unit.Tests.Customers;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;

namespace LoanManagementSystem.Services.Customers.Contracts
{
    public interface CustomerService
    {
       

        int Add(AddCustomerDto dto);
        void Register(int id);
        void Update(int id,UpdateCustomerDto dto);
    }
}
