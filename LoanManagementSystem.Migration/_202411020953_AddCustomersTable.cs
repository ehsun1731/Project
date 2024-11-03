using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagementSystem.Migrations
{
    [Migration(202411020953)]
    public class _202411020953_AddCustomersTable : Migration
    {
        public override void Up()
        {
            Create.Table("Customers")
          .WithColumn("Id").AsInt32().Identity().PrimaryKey()
          .WithColumn("Name").AsString(200).NotNullable()
          .WithColumn("LastName").AsString(200).NotNullable()
          .WithColumn("Email").AsString(200).Nullable()
          .WithColumn("NationalCode").AsString(10).Nullable()
          .WithColumn("PhoneNumber").AsString(10).Nullable().
          WithColumn("IsActive").AsBoolean().Nullable().WithDefaultValue(false);





        }
        public override void Down()
        {
            Delete.Table("Customers");
  
        }

    }
}
