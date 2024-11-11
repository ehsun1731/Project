using LoanManagementSystem.Entities.CustomerLoans.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;

namespace LoanManagementSystem.Services.Installments.Contracts.DTOs
{
    public class AddInstallmentsDto
    {
        public double LoanOfferInstallmentsCount { get; set; }
        public CustomerLoanStatus Status { get; set; }
        public DateTime CustomerLoanStartDate { get; set; }
    }
}
