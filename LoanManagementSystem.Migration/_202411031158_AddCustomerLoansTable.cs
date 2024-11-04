using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Migrations
{
    [Migration(202411031158)]
   public class _202411031158_AddCustomerLoansTable : Migration
    {
        public override void Up()
        {
            Create.Table("CustomerLoans")
              .WithColumn("Id").AsInt32().Identity().PrimaryKey()
              .WithColumn("StartDate").AsDateTime().Nullable()
              .WithColumn("Status").AsInt32().WithDefaultValue("1").NotNullable()
              .WithColumn("CustomerId").AsInt32().NotNullable()
              .WithColumn("LoanOfferId").AsInt32().NotNullable();
        }
        public override void Down()
        {
            Delete.Table("CustomerLoans");
            
        }

    }
}
