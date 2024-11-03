using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.CustomerFinancials
{
    public class EFCustomerFinancialRepository(
        EfDataContext context):CustomerFinanciallRepository
    {
    }
}
