using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Migrations
{
    [Migration(202411031208)]
    public class _202411031208_AddCustomerFinancialsTable : Migration
    {
        public override void Up()
        {
            Create.Table("CustomerFinancials")
          .WithColumn("Id").AsInt32().Identity().PrimaryKey()
          .WithColumn("JobType").AsString().NotNullable()
          .WithColumn("Income").AsDouble().NotNullable()
          .WithColumn("Property").AsDouble().NotNullable()
          .WithColumn("CustomerId").AsInt32().NotNullable();
        }
        public override void Down()
        {
            Delete.Table("CustomerFinancials");
        }

    }
}
