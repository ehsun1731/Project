using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.CustomersFinancialIs
{
  public  class CustomerFinanciallAppService(
      UnitOfWork unitOfWork,
      CustomerLoanRepository customerLoanRepository):CustomerFinanciallService
    {
    }
}
