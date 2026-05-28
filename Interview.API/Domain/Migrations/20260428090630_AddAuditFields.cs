using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Domain.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreateBy",
                table: "Documents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdateBy",
                table: "Documents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Documents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "System", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "System", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "System", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "System", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreateBy", "UpdateBy", "UpdatedAt" },
                values: new object[] { "System", "Admin", new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateBy",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "UpdateBy",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Documents");
        }
    }
}
