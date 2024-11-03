using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Migrations
{
    [Migration(202411031722)]
    public class _202411031722_AddLoanOffersTable : Migration
    {
        public override void Up()
        {
            Create.Table("LoanOffers")
           .WithColumn("Id").AsInt32().Identity().PrimaryKey()
           .WithColumn("Title").AsString().NotNullable()
           .WithColumn("DurationAsMounth").AsInt32().NotNullable()
           .WithColumn("TotalAmount").AsDouble().NotNullable()
           .WithColumn("MounthlyAmount").AsDouble().NotNullable()
           .WithColumn("AnnualInterestRate").AsDouble().NotNullable()
           .WithColumn("MountlyPenalty").AsDouble().NotNullable();
        }
        public override void Down()
        {
            Delete.Table("LoanOffers");
        }

    }
}
