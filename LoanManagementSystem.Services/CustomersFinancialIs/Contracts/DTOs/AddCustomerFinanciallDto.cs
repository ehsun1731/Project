using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs
{
    public class AddCustomerFinanciallDto
    {
        public double Income { get; set; }
        public Job JobType { get; set; }
        public double Property { get; set; }
    }
}
