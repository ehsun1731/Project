using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts
{
    public interface CustomerLoanRepository
    {
        void Add(CustomerLoan customerLoan);
        public RateDTO? Rate(int customerLoanId);
         AddInstallmentsDto AddInstallmentsQuery(int customerLoanId);
        CustomerLoan FindPendingById(int customerloanId);
        double? GetTotaLaPaiment(int customerLoanId);
        public double? GetTotalPaid(int customerLoanId);
        CustomerLoan FindRefundingOrApprovedOrDelayedById(int customerLoanId);
        CustomerLoan FindRefundingOrDelayedById(int customerLoanId);
        void Update(CustomerLoan customerloan);
    }
}
