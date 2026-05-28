using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Domain.Migrations
{
    /// <inheritdoc />
    public partial class RenameAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Documents",
                newName: "ModifiedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateBy",
                table: "Documents",
                newName: "ModifiedBy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "Documents",
                newName: "UpdateBy");

            migrationBuilder.RenameColumn(
                name: "ModifiedAt",
                table: "Documents",
                newName: "UpdatedAt");
        }
    }
}
