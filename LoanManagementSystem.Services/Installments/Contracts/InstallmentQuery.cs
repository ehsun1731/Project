using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Installments.Contracts
{
    public interface InstallmentQuery
    {
        bool IsThereAnyDelayed(int customerId);
        double CountOfDelayed(int customerId);
        double StatusIsNotNullCount(int customerLoanId);
    }
}
