using LoanManagementSystem.Entities.Installments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Installments.Contracts
{
    public interface InstallmentRepository
    {
        void AddRange(List<Installment> instalments);
        Installment FindById(int installmentId);
        void Update(Installment installment);
    }
}
