using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs
{
    public class ClosedCustomerLoansDtos
    {
        public int CustomerLoanID { get; set; }
        public double TotalAmount { get; set; }
        public double InstallmentsCount { get; set; }
        public double TotalLateFees { get; set; }
    }
}
