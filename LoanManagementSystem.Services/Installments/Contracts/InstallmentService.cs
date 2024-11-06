using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Installments.Contracts
{
    public interface InstallmentService
    {
        void AddRange(int customerLoanId);
        UpdateStatusDelayedCustomerLoanDto Pay(int installmentId, PayInstalmentDto dto);
    }
}
