namespace Domain.Dtos.Responses;

public class DocumentResponseDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string? ApprovalReason { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public string CreateBy { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
}
