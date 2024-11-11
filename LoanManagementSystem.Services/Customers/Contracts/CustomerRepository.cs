using LoanManagementSystem.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Services.Customers.Contracts
{
    public interface CustomerRepository
    {
        bool IsExist(int customerId);
        bool IsExistAndActive(int customerId);
        void Add(Customer customer);
        Customer FindById(int customerId);
     
        void Update(Customer customer);
    }
}
