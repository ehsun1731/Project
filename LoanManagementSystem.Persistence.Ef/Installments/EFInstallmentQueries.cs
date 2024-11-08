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
       
    }
}
