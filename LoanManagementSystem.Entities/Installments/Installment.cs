using LoanManagementSystem.Entities.CustomerLoans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Entities.Installments
{
    public class Installment
    {
        public int Id { get; set; }
        public DateTime? PaidDate { get; set; }

        public DateTime DueDate { get; set; }
        public bool? IsDelayed { get; set; }
        public  int CustomerLoanId { get; set; }
        public CustomerLoan CustomerLoan { get; set; } = new CustomerLoan();
    }
}
