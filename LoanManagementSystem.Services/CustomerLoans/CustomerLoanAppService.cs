using LoanManagementSystem.Entities.CustomerLoans;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts.DTOs;
using LoanManagementSystem.Services.CustomerLoans.Contracts.Exeptions;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Exeptions;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.Installments.Contracts;
using LoanManagementSystem.Services.LoanOffers.Contracts;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomerLoans.Contracts.CustomerLoanStatuses;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;

namespace LoanManagementSystem.Services.CustomerLoans
{
    public class CustomerLoanAppService(
        UnitOfWork unitOfWork,
        CustomerLoanRepository customerLoanRepository,
        CustomerLoanQuery customerLoanQuery,
        CustomerQuery customerQuery,
        LoanOfferQuery loanOfferQuery
       
          )
        : CustomerLoanService
    {
        public int Add(int customerId, int loanOfferId)
        {
            if (!customerQuery.IsExist(customerId))
                throw new CustomerNotFound();
            if (!loanOfferQuery.IsExist(loanOfferId))
                throw new LoanOfferNotFound();

            var customerLoan = new CustomerLoan()
            {
                CustomerId=customerId,
                LoanOfferId=loanOfferId
            };
            customerLoanRepository
                .Add(customerLoan);
            unitOfWork
                .Save();
            return customerLoan.Id;

        }

        

        public double Approvment( int customerloanId)

        {

            var customerLoan = customerLoanRepository
                .FindById(customerloanId)
                 ?? throw new CustomerLoanNotFound();
          
            double rate = 
               customerLoanQuery
                .Rate(customerloanId);
          

            if (rate<60)
                customerLoan.Status = CustomerLoanStatus.Rejected;
            if (60<rate)
                customerLoan.Status = CustomerLoanStatus.Approved;

            customerLoanRepository.Update(customerLoan);
            unitOfWork.Save();
            return rate;
        }

        public void Refunding(int customerLoanId, UpdateStatusRefundCustomerLoanDto dto)
        {
            var customerLoan = customerLoanRepository
                .FindById(customerLoanId)
                 ?? throw new CustomerLoanNotFound();
            customerLoan.StartDate = dto.StartDate;
            customerLoan.Status = CustomerLoanStatus.Refunding;
            customerLoanRepository.Update(customerLoan);
            unitOfWork.Save();


        }

        public void Delayed(UpdateStatusDelayedCustomerLoanDto dto)
        {

            var customerLoan = customerLoanRepository
                .FindById(dto.CustomerLoanId)
                 ?? throw new CustomerLoanNotFound();

            if (dto.IsDelayed)
            {
                customerLoan.Status = CustomerLoanStatus.Delayed;
                customerLoanRepository
                    .Update(customerLoan);
                unitOfWork.Save();
            }
            else
                throw new PaymentIsInTime();

        }
        public void Close(int customerLoanId)
        {
            var isClose = 
                customerLoanQuery
                .IsClose(customerLoanId);
            if (isClose == false)
                throw new AccountNotSettled();
            else if(isClose==true)
            {
                var customerLoan = customerLoanRepository
                    .FindById(customerLoanId)
                    ?? throw new CustomerLoanNotFound();
                customerLoan.Status = CustomerLoanStatus.Closed;
                customerLoanRepository
                    .Update(customerLoan);
                unitOfWork.Save();

            }
        }



    }
}
