using LoanManagementSystem.Entities.CustomersFinancialIs.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs
{
  public  class UpdateCustomerFinanciallDto
    {
        public double Income { get; set; }
        public Jobs.Job JobType { get; set; }
        public double Property { get; set; }
    }
}
