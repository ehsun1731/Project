using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts
{
    public interface CustomerFinanciallRepository
    {
        void Add(CustomerFinancial customerFinanciall);
        CustomerFinancial FindByCustomerId(int customerId);
        GetFinanciallCustomerDto GetByCustomerId(int customerId);
        bool IsCustomerFinanciallExist(int customerId);
        void Update(CustomerFinancial customerFinanciall);
    }
}
