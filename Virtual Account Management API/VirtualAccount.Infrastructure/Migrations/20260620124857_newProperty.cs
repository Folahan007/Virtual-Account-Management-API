using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Virtual_Account_Management_API.VirtualAccount.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShouldCreate",
                table: "VirtualAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "VirtualAccounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShouldCreate",
                table: "VirtualAccounts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "VirtualAccounts");
        }
    }
}
