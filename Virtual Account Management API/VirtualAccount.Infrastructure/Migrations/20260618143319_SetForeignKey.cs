using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Virtual_Account_Management_API.VirtualAccount.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SetForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankEndPoint_BankDetails_BankDetailsBankCode",
                table: "BankEndPoint");

            migrationBuilder.DropIndex(
                name: "IX_BankEndPoint_BankDetailsBankCode",
                table: "BankEndPoint");

            migrationBuilder.DropColumn(
                name: "BankDetailsBankCode",
                table: "BankEndPoint");

            migrationBuilder.AlterColumn<string>(
                name: "BankCode",
                table: "BankEndPoint",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_BankEndPoint_BankCode",
                table: "BankEndPoint",
                column: "BankCode");

            migrationBuilder.AddForeignKey(
                name: "FK_BankEndPoint_BankDetails_BankCode",
                table: "BankEndPoint",
                column: "BankCode",
                principalTable: "BankDetails",
                principalColumn: "BankCode",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankEndPoint_BankDetails_BankCode",
                table: "BankEndPoint");

            migrationBuilder.DropIndex(
                name: "IX_BankEndPoint_BankCode",
                table: "BankEndPoint");

            migrationBuilder.AlterColumn<string>(
                name: "BankCode",
                table: "BankEndPoint",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)");

            migrationBuilder.AddColumn<string>(
                name: "BankDetailsBankCode",
                table: "BankEndPoint",
                type: "nvarchar(100)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankEndPoint_BankDetailsBankCode",
                table: "BankEndPoint",
                column: "BankDetailsBankCode");

            migrationBuilder.AddForeignKey(
                name: "FK_BankEndPoint_BankDetails_BankDetailsBankCode",
                table: "BankEndPoint",
                column: "BankDetailsBankCode",
                principalTable: "BankDetails",
                principalColumn: "BankCode");
        }
    }
}
