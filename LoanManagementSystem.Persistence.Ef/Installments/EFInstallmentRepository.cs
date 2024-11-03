using LoanManagementSystem.Services.Installments.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Installments
{
    public class EFInstallmentRepository(
        EfDataContext context):InstallmentRepository
    {
    }
}
