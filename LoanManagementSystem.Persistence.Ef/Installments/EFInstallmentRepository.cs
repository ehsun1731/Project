using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Services.Installments.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Installments
{
    public class EFInstallmentRepository(
        EfDataContext context) : InstallmentRepository
    {
        public void AddRange(List<Installment> instalments)
        {
            context
                .Set<Installment>()
                .AddRange(instalments);
        }

        public Installment FindById(int installmentId)
        {
           return context
                .Set<Installment>()
                .FirstOrDefault(
               _ => 
               _.Id == installmentId);
        }

        public void Update(Installment installment)
        {
            context
                .Set<Installment>()
                .Update(installment);
        }
    }
}
