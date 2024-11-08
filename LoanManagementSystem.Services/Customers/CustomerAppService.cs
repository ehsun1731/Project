using LoanManagementSystem.Entities.Customers;
using LoanManagementSystem.Services.Customers.Contracts;
using LoanManagementSystem.Services.Customers.Contracts.DTOs;
using LoanManagementSystem.Services.Customers.Exeptions;
using LoanManagementSystem.Services.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Customers
{
    public class CustomerAppService(
        UnitOfWork unitOfWork,
        CustomerRepository customerRepository
        ) : CustomerService
    {
        public int Add(AddCustomerDto dto)
        {
            var customer = new Customer()
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Email = dto.Email,
                NationalCode = dto.NationalCode,
                PhoneNumber = dto.PhoneNumber
            };
            customerRepository
                .Add(customer);
            unitOfWork
                .Save();
                return customer.Id;
        }

        public void Register(int customerId)
        {
            var customer = customerRepository
                .FindById(customerId)
                  ?? throw new CustomerNotFound();
            if (
                customer.NationalCode != null &&
                customer.PhoneNumber != null &&
                customer.Email != null)
            {
                customer.IsActive = true;
                customerRepository
                    .Update(customer);
                unitOfWork
                    .Save();
            }
            else throw new IncompleteCustomerInformation();

        }

        public void Update(int id,UpdateCustomerDto dto)
        {
            var customer = customerRepository
                .FindById(id)
                 ?? throw new CustomerNotFound();
            if (customer.IsActive == true)
            {
                customer.Name = dto.Name;
                customer.LastName = dto.LastName;
                customer.NationalCode = dto.NationalCode;
                customer.PhoneNumber = dto.PhoneNumber;
                customer.Email = dto.Email;
                customerRepository
                    .Update(customer);
                unitOfWork
                    .Save();
            }
            else throw new CustomerIsNotRegistered();


        }
    }
}
