namespace Domain.Dtos.Requests;

public class RejectDocumentRequestDto
{
    public List<int> Ids { get; set; } = new();
    public string Reason { get; set; } = string.Empty;
}
