using LoanManagementSystem.Entities.Installments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.Installments
{
    public class EFInstallmentEntitymap : IEntityTypeConfiguration<Installment>
    {
        public void Configure(EntityTypeBuilder<Installment> builder)
        {
            builder
                .ToTable("Installments");
            
            builder
                .HasKey(_ => _.Id);
            builder
                .Property(_ => _.Id)
                .UseIdentityColumn();
            builder
                .Property(_ => _.PaidDate)
                .IsRequired(false);
            builder
              .Property(_ => _.DueDate)
              .IsRequired();
            builder
              .Property(_ => _.IsDelayed)
              .IsRequired(false);
            builder
              .Property(_ => _.CustomerLoanId)
              .IsRequired();

            builder
                .HasOne(_ => _.CustomerLoan)
                .WithMany(_ => _.Installments)
                .HasForeignKey(_ => _.CustomerLoanId);
        }
    }
}
