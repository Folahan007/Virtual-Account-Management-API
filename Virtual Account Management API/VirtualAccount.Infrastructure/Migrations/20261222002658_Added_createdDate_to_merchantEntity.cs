using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Virtual_Account_Management_API.VirtualAccount.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Added_createdDate_to_merchantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VirtualAccounts",
                table: "VirtualAccounts");

            migrationBuilder.RenameTable(
                name: "VirtualAccounts",
                newName: "MerchantAccounts");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "MerchantAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_MerchantAccounts",
                table: "MerchantAccounts",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MerchantAccounts",
                table: "MerchantAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "MerchantAccounts");

            migrationBuilder.RenameTable(
                name: "MerchantAccounts",
                newName: "VirtualAccounts");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VirtualAccounts",
                table: "VirtualAccounts",
                column: "Id");
        }
    }
}
