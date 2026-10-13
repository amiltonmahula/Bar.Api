using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bar.Api.Migrations
{
    /// <inheritdoc />
    public partial class EnumSexo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Customers",
                newName: "ESexo");

            migrationBuilder.AddColumn<int>(
                name: "ERole",
                table: "Customers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ERole",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "ESexo",
                table: "Customers",
                newName: "Role");
        }
    }
}
