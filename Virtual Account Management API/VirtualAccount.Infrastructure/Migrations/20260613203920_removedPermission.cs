using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Virtual_Account_Management_API.VirtualAccount.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removedPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Desciription",
                table: "Role");

            migrationBuilder.RenameColumn(
                name: "Permissions",
                table: "Role",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Role",
                newName: "Permissions");

            migrationBuilder.AddColumn<string>(
                name: "Desciription",
                table: "Role",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
