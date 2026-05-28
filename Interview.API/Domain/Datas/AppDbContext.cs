using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Domain.Datas;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Detail).HasMaxLength(500);
            entity.Property(e => e.ApprovalReason).HasMaxLength(500);
            entity.Property(e => e.Status).HasConversion<byte>();
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.ModifiedBy).HasMaxLength(50);
        });

        // Seed mockup data
        modelBuilder.Entity<Document>().HasData(
            new Document
            {
                Id = 1,
                DocumentNumber = "DOC-2025-001",
                Description = "รายการที่ 1",
                Detail = "ขออนุมัติจัดซื้ออุปกรณ์คอมพิวเตอร์",
                Status = DocumentStatus.Pending,
                CreatedAt = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "System"
            },
            new Document
            {
                Id = 2,
                DocumentNumber = "DOC-2025-002",
                Description = "รายการที่ 2",
                Detail = "ขออนุมัติค่าใช้จ่ายเดินทาง",
                Status = DocumentStatus.Approved,
                ApprovalReason = "ตรวจสอบแล้วถูกต้อง",
                ApprovedAt = new DateTime(2025, 1, 12, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 11, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 12, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            },
            new Document
            {
                Id = 3,
                DocumentNumber = "DOC-2025-003",
                Description = "รายการที่ 3",
                Detail = "ขออนุมัติซื้อซอฟต์แวร์ลิขสิทธิ์",
                Status = DocumentStatus.Rejected,
                ApprovalReason = "งบประมาณไม่เพียงพอ",
                ApprovedAt = new DateTime(2025, 1, 13, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 12, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 13, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            },
            new Document
            {
                Id = 4,
                DocumentNumber = "DOC-2025-004",
                Description = "รายการที่ 4",
                Detail = "ขออนุมัติจัดซื้อเฟอร์นิเจอร์สำนักงาน",
                Status = DocumentStatus.Pending,
                CreatedAt = new DateTime(2025, 1, 14, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 14, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "System"
            },
            new Document
            {
                Id = 5,
                DocumentNumber = "DOC-2025-005",
                Description = "รายการที่ 5",
                Detail = "ขออนุมัติค่าอบรมพนักงาน",
                Status = DocumentStatus.Approved,
                ApprovalReason = "เห็นชอบตามแผนพัฒนาบุคลากร",
                ApprovedAt = new DateTime(2025, 1, 16, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 16, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            },
            new Document
            {
                Id = 6,
                DocumentNumber = "DOC-2025-006",
                Description = "รายการที่ 6",
                Detail = "ขออนุมัติจ้างพนักงานชั่วคราว",
                Status = DocumentStatus.Rejected,
                ApprovalReason = "ขัดต่อนโยบายการจ้างงาน",
                ApprovedAt = new DateTime(2025, 1, 18, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 17, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 18, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            },
            new Document
            {
                Id = 7,
                DocumentNumber = "DOC-2025-007",
                Description = "รายการที่ 7",
                Detail = "ขออนุมัติซ่อมแซมอาคาร",
                Status = DocumentStatus.Pending,
                CreatedAt = new DateTime(2025, 1, 19, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 19, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "System"
            },
            new Document
            {
                Id = 8,
                DocumentNumber = "DOC-2025-008",
                Description = "รายการที่ 8",
                Detail = "ขออนุมัติค่าไฟฟ้าเพิ่มเติม",
                Status = DocumentStatus.Pending,
                CreatedAt = new DateTime(2025, 1, 20, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 20, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "System"
            },
            new Document
            {
                Id = 9,
                DocumentNumber = "DOC-2025-009",
                Description = "รายการที่ 9",
                Detail = "ขออนุมัติจัดกิจกรรมสัมมนา",
                Status = DocumentStatus.Approved,
                ApprovalReason = "อนุมัติตามงบประมาณที่เหลือ",
                ApprovedAt = new DateTime(2025, 1, 22, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 21, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 22, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            },
            new Document
            {
                Id = 10,
                DocumentNumber = "DOC-2025-010",
                Description = "รายการที่ 10",
                Detail = "ขออนุมัติซื้อยานพาหนะ",
                Status = DocumentStatus.Rejected,
                ApprovalReason = "เกินวงเงินที่กำหนด",
                ApprovedAt = new DateTime(2025, 1, 24, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2025, 1, 23, 0, 0, 0, DateTimeKind.Utc),
                ModifiedAt = new DateTime(2025, 1, 24, 0, 0, 0, DateTimeKind.Utc),
                CreateBy = "System",
                ModifiedBy = "Admin"
            }
        );
    }
}
