using LoanManagementSystem.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Customers
{
    public class EFCustomersEntityMap : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder
                .HasKey(_ => _.Id);
            builder
                .Property(_ => _.Id)
                .UseIdentityColumn();
            builder
                .Property(_ => _.Name)
                .HasMaxLength(200)
                .IsRequired();
            builder
                .Property(_ => _.LastName)
                .HasMaxLength(200)
                .IsRequired();
            builder
                .Property(_ => _.IsActive)
                .HasDefaultValue(false)
                .IsRequired();
            builder
                .Property(_ => _.NationalCode)
                .HasMaxLength(10)
                .IsRequired(false);
            builder
             .Property(_ => _.Email)
             .HasMaxLength(200)
             .IsRequired(false);
            builder
                .Property(_ => _.PhoneNumber)
                .HasMaxLength(10)
               .IsRequired(false);

        }
    }
}
