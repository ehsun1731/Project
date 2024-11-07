using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Services.Installments.Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Installments
{
    public class EFInstallmentQueries(EfDataContext context) : InstallmentQuery
    {
        public double CountOfDelayed(int customerId)
        {
            return context
               .Set<Installment>().
               Count(_ =>
               _.CustomerLoan.CustomerId == customerId
               && _.IsDelayed == true);
        }

        public bool IsThereAnyDelayed(int customerId)
        {
             return context
                .Set<Installment>()
                .Any(_ => 
                _.CustomerLoan.CustomerId == customerId
                && _.IsDelayed==true);
        }

        public double StatusIsNotNullCount(int customerLoaId)
        {
             return context
                .Set<Installment>()
                .Count(_ => 
                _.CustomerLoanId == customerLoaId  &&
                _.IsDelayed != null);
        }
    }
}
