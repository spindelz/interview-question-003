namespace Domain.Dtos.Requests;

public class ApproveDocumentRequestDto
{
    public List<int> Ids { get; set; } = new();
    public string Reason { get; set; } = string.Empty;
}
