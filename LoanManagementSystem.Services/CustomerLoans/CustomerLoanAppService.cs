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
            if (!customerQuery.IsExistAndActive(customerId))
                throw new CustomerNotFound();
            if (!loanOfferQuery.IsExist(loanOfferId))
                throw new LoanOfferNotFound();

            var customerLoan = new CustomerLoan()
            {
                CustomerId = customerId,
                LoanOfferId = loanOfferId
            };
            customerLoanRepository
                .Add(customerLoan);
            unitOfWork
                .Save();
            return customerLoan.Id;

        }

        public void Approvment(int customerloanId, UpdateStatusApproveCustomerLoanDto dto)

        {
            var customerLoan = customerLoanRepository
                            .FindPendingById(customerloanId)
                             ?? throw new CustomerLoanNotFound();
            double rate = customerLoanQuery
                            .Rate(customerloanId);

            if (rate < 60)
            {
                customerLoan.Status = CustomerLoanStatus.Rejected;
            }
            if (60 <= rate)
            {
                customerLoan.Status = CustomerLoanStatus.Approved;
                customerLoan.StartDate = dto.StartDate;
            }
            customerLoanRepository.Update(customerLoan);
            unitOfWork.Save();

        }

        public void RefundingOrDelay(DelayedOrRefundingCustomerLoanDto dto)
        {

            var customerLoan = customerLoanRepository
                .FindRefundingOrApprovedOrDelayedById(dto.CustomerLoanId)
                 ?? throw new CustomerLoanNotFound();
            if (customerLoan.Status != CustomerLoanStatus.Delayed)
            {
                if (!dto.IsDelayed)
                {
                    customerLoan.Status = CustomerLoanStatus.Refunding;
                }
                else
                {
                    customerLoan.Status = CustomerLoanStatus.Delayed;
                }
                customerLoanRepository
                    .Update(customerLoan);
                unitOfWork.Save();
            }


        }
        public void Close(int customerLoanId)
        {
            var doesClose =
                customerLoanQuery
                .DoesClose(customerLoanId);
            if (doesClose == false)
                throw new AccountNotSettled();

            var customerLoan = customerLoanRepository
                    .FindRefundingOrDelayedById(customerLoanId)
                    ?? throw new CustomerLoanNotFound();
            customerLoan.Status = CustomerLoanStatus.Closed;
            customerLoanRepository
                .Update(customerLoan);
            unitOfWork.Save();

        }

    }
}
