
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts
{
    public interface CustomerFinanciallService
    {
        int Add(int id, AddCustomerFinanciallDto dto);
        void Update(int id, UpdateCustomerFinanciallDto dto);
    }
}
