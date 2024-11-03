using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomerLoans
{
    public class CustomerLoanAppService(
        UnitOfWork unitOfWork,
        CustomerLoanRepository customerLoanRepository) :CustomerLoanService
    {
    }
}
