using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Entities.CustomerLoans.Contracts
{
    public class CustomerLoanStatuses
    {
        public enum CustomerLoanStatus
        {

            Pending = 1,
            Approved = 2,
            Rejected = 3,
            Refunding =4,
            Delayed=5,
            Closed=6
        }
    }
}
