using LoanManagementSystem.Entities.LoanOffers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Persistence.Ef.LoanOffers
{
    internal class EFLoanOfferEntityMap : IEntityTypeConfiguration<LoanOffer>
    {
        public void Configure(EntityTypeBuilder<LoanOffer> builder)
        {
            builder
                .ToTable("LoanOffers");

            builder
                .HasKey(_ => _.Id);
            builder
                .Property(_ => _.Id)
                .UseIdentityColumn();
            builder
                .Property(_ => _.Title)
                .IsRequired();
            builder
              .Property(_ => _.DurationAsMounth)
              .IsRequired();
            builder
              .Property(_ => _.TotalAmount)
              .IsRequired();
            builder
             .Property(_ => _.MounthlyAmount)
             .IsRequired();
            builder
              .Property(_ => _.AnnualInterestRate)
              .IsRequired();
            builder
             .Property(_ => _.MountlyPenalty)
             .IsRequired();

        }
    }
}
