using LoanManagementSystem.Entities.CustomersFinancialIs;
using LoanManagementSystem.Entities.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomerLoans.Contracts;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.DTOs;
using LoanManagementSystem.Services.CustomersFinancialIs.Contracts.Exeptions;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoanManagementSystem.Entities.CustomersFinancialIs.Contracts.Jobs;
using static LoanManagementSystem.Entities.LoanOffers.Contracts.LoanTypes;

namespace LoanManagementSystem.Services.CustomersFinancialIs
{
    public class CustomerFinanciallAppService(
        UnitOfWork unitOfWork,
        CustomerFinanciallRepository customerFinanciallRepository,
        CustomerQuery customerQuery,
        CustomerFinanciallQuery customerFinanciallQuery)
      : CustomerFinanciallService
    {
        public int Add(int customerId, AddCustomerFinanciallDto dto)
        {
            if (!customerQuery
                .IsExist(customerId))
                throw new CustomerDoesntExist();
            if (customerFinanciallQuery
                .IsCustomerFinanciallExist(customerId))
                throw new CustomerAlreadyHaveAFinancialInformation();
            if (!Enum.IsDefined(typeof(Job), dto.JobType))
                throw new InvalidJobType();
            var customerFinanciall = new CustomerFinancial()
            {
                CustomerId = customerId,
                Income = dto.Income,
                JobType = dto.JobType,
                Property = dto.Property

            };
            customerFinanciallRepository
                .Add(customerFinanciall);
            unitOfWork
                .Save();
            return customerFinanciall.Id;
        }

        public void Update(int customerId, UpdateCustomerFinanciallDto dto)
        {
            var customerFinanciall = customerFinanciallRepository
                .FindByCustomerId(customerId)
                ?? throw new CustomerFinancialDoesntExist();
            if (!Enum.IsDefined(typeof(Job), dto.JobType))
                throw new InvalidJobType();
            customerFinanciall.Income = dto.Income;
            customerFinanciall.JobType = dto.JobType;
            customerFinanciall.Property = dto.Property;
            customerFinanciallRepository
                .Update(customerFinanciall);
            unitOfWork
                .Save();

        }
    }
}
