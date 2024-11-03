using LoanManagementSystem.Entities.CustomerLoans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.CustomerLoans
{
    public class EFCustomerLoanEntityMap : IEntityTypeConfiguration<CustomerLoan>
    {
        public void Configure(EntityTypeBuilder<CustomerLoan> builder)
        {
            builder
                .ToTable("CustomerLoans");

            builder
                .HasKey(_ => _.Id);
            builder
                .Property(_ => _.Id)
                .UseIdentityColumn();
            builder
             .Property(_ => _.StartDate)
             .IsRequired(false);
            builder
                .Property(_ => _.Status)
                .IsRequired();
            builder
              .Property(_ => _.CustomerId)
              .IsRequired();
            builder
             .Property(_ => _.LoanOfferId)
             .IsRequired();
        }
    }
}
