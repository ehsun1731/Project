using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts
{
    public interface CustomerFinanciallQuery
    {
     
        bool IsCustomerFinanciallExist(int customerId);
    }
}
