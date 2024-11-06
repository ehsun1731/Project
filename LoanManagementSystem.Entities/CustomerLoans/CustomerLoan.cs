using LoanManagementSystem.Entities.Installments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Entities.CustomerLoans
{
    public class CustomerLoan
    {
        public int Id { get; set; }
        public CustomerLoanStatus Status { get; set; } = CustomerLoanStatus.Pending;
        public DateTime? StartDate { get; set; }
        public int LoanOfferId { get; set; }
        public int CustomerId { get; set; }
        public List<Installment> Installments { get; set; } = [];


    }
}
