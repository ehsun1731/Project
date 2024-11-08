using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Entities.LoanOffers;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Persistence.Ef.CustomerFinancials
{
    public class EFCustomerFinanciallQuery(EfDataContext context):CustomerFinanciallQuery
    {
        public bool IsCustomerFinanciallExist(int customerId)
        {
            return context
                .Set<CustomerFinancial>()
                .Any(_ => _.CustomerId == customerId);
        }
       
    }
}
