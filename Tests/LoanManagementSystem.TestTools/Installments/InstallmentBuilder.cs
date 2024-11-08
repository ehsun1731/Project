using LoanManagementSystem.Entities.Installments;
using LoanManagementSystem.Services.Installments.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.TestTools.Installments
{
    public class InstallmentBuilder
    {
        private readonly Installment _installment;
        public InstallmentBuilder()
        {
            _installment = new Installment()
            {
                CustomerLoanId = 1,
                DueDate = new DateTime(2020, 1, 1),
                IsDelayed = false,
                PaidDate = null,
            };
        }
        public InstallmentBuilder WithpaidDate(DateTime date)
        {
            _installment.PaidDate = date;
            return this;
        }
     
        public InstallmentBuilder WithDueDate(DateTime dateTime)
        {
            _installment.DueDate = dateTime;
            return this;
        }
        public InstallmentBuilder WithCustomerLoanId(int customerloanId)
        {
            _installment.CustomerLoanId = customerloanId;
            return this;
        }
        public InstallmentBuilder WithIsDelayed(bool isDelayed)
        {
            _installment.IsDelayed = isDelayed;
            return this;
        }
        public Installment Build()
        {
            return _installment;
        }
    }
}
