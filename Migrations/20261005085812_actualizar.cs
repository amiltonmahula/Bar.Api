using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bar.Api.Migrations
{
    /// <inheritdoc />
    public partial class actualizar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ESexo",
                table: "Customers",
                newName: "Sexo");

            migrationBuilder.RenameColumn(
                name: "ERole",
                table: "Customers",
                newName: "Role");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sexo",
                table: "Customers",
                newName: "ESexo");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Customers",
                newName: "ERole");
        }
    }
}
