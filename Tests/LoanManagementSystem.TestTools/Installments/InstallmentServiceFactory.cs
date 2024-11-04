using LoanManagementSystem.Persistence.Ef;
using LoanManagementSystem.Persistence.Ef.Installments;
using LoanManagementSystem.Persistence.Ef.UnitOfWorks;
using LoanManagementSystem.Services.Installments;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Installments
{
    public static class InstallmentServiceFactory
    {
        public static InstallmentService CreatService(EfDataContext context)
        {
            var unitOfWork = new EfUnitOfWork(context);
            var installmentRepository = new EFInstallmentRepository(context);
            return new InstallmentAppService(unitOfWork,installmentRepository);
        }
    }
}
