using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs
{
    public class UpdateStatusDelayedCustomerLoanDto
    {
        public int CustomerLoanId { get; set; }
        public bool IsDelayed { get; set; }
    }
}
