using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Domain.Migrations
{
    /// <inheritdoc />
    public partial class InitDocumentApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Detail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    ApprovalReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Documents",
                columns: new[] { "Id", "ApprovalReason", "ApprovedAt", "CreatedAt", "Description", "Detail", "DocumentNumber", "Status" },
                values: new object[,]
                {
                    { 1, null, null, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 1", "รายละเอียด 1", "DOC-2025-001", (byte)0 },
                    { 2, null, null, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 2", "รายละเอียด 2", "DOC-2025-002", (byte)1 },
                    { 3, null, null, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 3", "รายละเอียด 3", "DOC-2025-003", (byte)2 },
                    { 4, null, null, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 4", "รายละเอียด 4", "DOC-2025-004", (byte)0 },
                    { 5, null, null, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 5", "รายละเอียด 5", "DOC-2025-005", (byte)1 },
                    { 6, null, null, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 6", "รายละเอียด 6", "DOC-2025-006", (byte)2 },
                    { 7, null, null, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 7", "รายละเอียด 7", "DOC-2025-007", (byte)0 },
                    { 8, null, null, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 8", "รายละเอียด 8", "DOC-2025-008", (byte)0 },
                    { 9, null, null, new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 9", "รายละเอียด 9", "DOC-2025-009", (byte)1 },
                    { 10, null, null, new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), "รายการที่ 10", "รายละเอียด 10", "DOC-2025-010", (byte)2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documents");
        }
    }
}
