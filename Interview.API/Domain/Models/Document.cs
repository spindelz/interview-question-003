namespace Domain.Models;

public enum DocumentStatus
{
    Pending = 0,   // รออนุมัติ
    Approved = 1,  // อนุมัติ
    Rejected = 2   // ไม่อนุมัติ
}

public class Document
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public string? ApprovalReason { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    public string CreateBy { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
}
