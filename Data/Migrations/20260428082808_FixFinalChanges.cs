using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpendWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixFinalChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "value",
                table: "Expenses",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "Expenses",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "Expenses",
                newName: "value");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Expenses",
                newName: "description");
        }
    }
}
