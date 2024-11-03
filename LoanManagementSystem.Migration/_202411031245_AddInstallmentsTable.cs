using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Migrations
{
    [Migration(202411031245)]
    public class _202411031245_AddInstallmentsTable : Migration
    {

        public override void Up()
        {
            Create.Table("Installments")
          .WithColumn("Id").AsInt32().Identity().PrimaryKey()
          .WithColumn("PaidDate").AsDateTime().Nullable()
          .WithColumn("DueDate").AsDateTime().NotNullable()
          .WithColumn("IsDelayed").AsBoolean().Nullable()
          .WithColumn("CustomerLoanId").AsInt32().NotNullable()
          .ForeignKey("FK_Installments_CustomerLoans", "CustomerLoans", "Id");
        }
        public override void Down()
        {
            Delete.Table("Installments");
        }
    }
}
