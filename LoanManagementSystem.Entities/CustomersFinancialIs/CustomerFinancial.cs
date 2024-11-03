using LoanManagementSystem.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Entities.CustomersFinancialIs
{
    public class CustomerFinancial
    {
        public int Id { get; set; }
        public double Income { get; set; }
        public Job JobType { get; set; }
        public double Property { get; set; }
        public int CustomerId { get; set; }




    }
}
