using LoanManagementSystem.Entities.LoanOffers.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Entities.LoanOffers
{
    public class LoanOffer
    {
        public int Id { get; set; }
       
        public required string Title { get; set; }
        public int DurationAsMounth { get; set; }
        public double TotalAmount { get; set; }
        public double MounthlyAmount { get; set; }
        public double AnnualInterestRate { get; set; }
        public double MountlyPenalty { get; set; }



    }
}
