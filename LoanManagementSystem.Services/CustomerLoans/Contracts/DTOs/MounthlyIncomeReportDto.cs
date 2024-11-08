using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs
{
   public  class MounthlyIncomeReportDto
    {
      
        
            public DateTime YearMonth { get; set; }
            public double TotalInterestIncome { get; set; }
            public double TotalLateFeeIncome { get; set; }
            public double TotalIncome { get; set; }
       
    }
}
