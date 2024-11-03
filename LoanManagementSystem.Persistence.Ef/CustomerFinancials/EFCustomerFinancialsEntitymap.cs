using LoanManagementSystem.Entities.CustomersFinancialIs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.CustomersFinancials
{
    public class EFCustomerFinancialsEntitymap : IEntityTypeConfiguration<CustomerFinancial>
    {
        public void Configure(EntityTypeBuilder<CustomerFinancial> builder)
        {
            builder.ToTable("CustomerFinancials");

            builder
                .HasKey(_ => _.Id);
            builder
                .Property(_ => _.Id)
                .UseIdentityColumn();
            builder
                .Property(_ => _.Income)
                .IsRequired();
            builder
               .Property(_ => _.JobType)
               .IsRequired();
            builder
              .Property(_ => _.Property)
              .IsRequired();
            builder
              .Property(_ => _.CustomerId)
              .IsRequired();

        }
    }
}
