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
        CustomerRepository customerRepository,
         LoanOfferRepository loanOfferRepository,
         CustomerFinanciallRepository customerFinanciallRepository,
         InstallmentQuery installmentQuery
       
          )
        : CustomerLoanService
    {
        public int Add(int customerId, int loanOfferId)
        {
            if (!customerRepository.IsExist(customerId))
                throw new CustomerNotFound();
            if (!loanOfferRepository.IsExist(loanOfferId))
                throw new LoanOfferNotFound();

            var customerLoan = new CustomerLoan()
            {
                CustomerId=customerId,
                LoanOfferId=loanOfferId
            };
            customerLoanRepository.Add(customerLoan);
            unitOfWork.Save();
            return customerLoan.Id;

        }

        private double Rating(GetFinanciallCustomerDto dto,
            double LoanOfferTotalAmount,
            bool isDelayed,
            double DelayedInstalmentsCount)
        {
            double propertyRate = 0;
            double incomeRate = 0;
            double jobRate = 0;
            double totalRate = 0;
            

            if (dto.JobType == Job.employee)
                jobRate = 20;
            else if (dto.JobType == Job.Selfemployed)
                jobRate = 10;
            if (dto.Income >= 10000000)
                incomeRate = 20;
            else if (5000000 < dto.Income && dto.Income < 10000000)
                incomeRate = 10;
            if (LoanOfferTotalAmount < dto.Property * 0.2)
                propertyRate = 20;
            if (dto.Property * 0.5 < LoanOfferTotalAmount && LoanOfferTotalAmount < dto.Property * 0.7)
                propertyRate = 10;
            totalRate = propertyRate + incomeRate + jobRate;
            if (isDelayed == false)
                totalRate += 30;
            totalRate -= DelayedInstalmentsCount * 5;

            return totalRate;


        }

        public double Approvment( int customerloanId)

        {

            var customerLoan = customerLoanRepository.FindById(customerloanId)
                 ?? throw new CustomerLoanNotFound();
            var dto =
                customerFinanciallRepository.GetByCustomerId(customerLoan.CustomerId)
                ?? throw new Exception();
            double loanOfferTotalAmount =
                loanOfferRepository
                .getTotalAmountById(customerLoan.LoanOfferId);///exeption benevisam
          
               
            bool isDelayed =
                installmentQuery
                .IsThereAnyDelayed(customerLoan.CustomerId);
            double countOfDelayedInstalments =
                installmentQuery
                .CountOfDelayed(customerLoan.CustomerId);
            double rate = 
                Rating(
                dto,
                loanOfferTotalAmount, 
                isDelayed,
                countOfDelayedInstalments);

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
            var customerLoan = customerLoanRepository.FindById(customerLoanId)
                 ?? throw new CustomerLoanNotFound();
            customerLoan.StartDate = dto.StartDate;
            customerLoan.Status = CustomerLoanStatus.Refunding;
            customerLoanRepository.Update(customerLoan);
            unitOfWork.Save();


        }

        public void Delayed(UpdateStatusDelayedCustomerLoanDto dto)
        {

            var customerLoan = customerLoanRepository.FindById(dto.CustomerLoanId)
                 ?? throw new CustomerLoanNotFound();

            if (dto.IsDelayed)
            {
                customerLoan.Status = CustomerLoanStatus.Delayed;
                customerLoanRepository.Update(customerLoan);
                unitOfWork.Save();
            }
            else
                throw new Exception();

        }
        public void Close(int customerLoanId,bool isClose)
        {
            if (isClose == false)
                throw new Exception();
            else
            {
                var customerLoan = customerLoanRepository.FindById(customerLoanId);
                customerLoan.Status = CustomerLoanStatus.Closed;
                customerLoanRepository.Update(customerLoan);
                unitOfWork.Save();

            }
        }



    }
}
