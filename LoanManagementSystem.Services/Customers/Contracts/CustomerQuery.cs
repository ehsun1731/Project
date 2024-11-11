using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Customers.Contracts
{
    public interface CustomerQuery
    {
        bool IsExist(int customerId);
        bool IsExistAndActive(int customerId);
    }
}
