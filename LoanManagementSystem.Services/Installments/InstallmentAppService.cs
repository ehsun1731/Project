using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Installments
{
    public class InstallmentAppService(
        UnitOfWork unitOfWork,
        InstallmentRepository installmentRepository): InstallmentService
    {




    }
}
