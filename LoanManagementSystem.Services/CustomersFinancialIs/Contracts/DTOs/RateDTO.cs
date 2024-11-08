using LoanManagementSystem.Entities.CustomersFinancialIs.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs
{
   public class RateDTO
    {
        public double Property { get; set; }
        public double Income { get; set; }
        public Jobs.Job Job { get; set; }
        public double TotalAmount { get; set; }
        public bool IsThereAnyDelayed { get; set; }
        public double DelayedInstalmentsPenalty { get; set; }
    }
}
