using Domain.Dtos.Requests;
using Domain.Dtos.Responses;
using Domain.Models;
using Domain.Repositories;

namespace Domain.Services;

public interface IDocumentService
{
    Task<List<DocumentResponseDto>> ListAsync();
    Task<bool> ApproveAsync(ApproveDocumentRequestDto request);
    Task<bool> RejectAsync(RejectDocumentRequestDto request);
}

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepo;

    public DocumentService(IDocumentRepository documentRepo)
    {
        _documentRepo = documentRepo;
    }

    public async Task<List<DocumentResponseDto>> ListAsync()
    {
        var documents = await _documentRepo.ListAsync();
        return documents
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => new DocumentResponseDto
            {
                Id = d.Id,
                DocumentNumber = d.DocumentNumber,
                Description = d.Description,
                Detail = d.Detail,
                Status = (int)d.Status,
                StatusText = d.Status switch
                {
                    DocumentStatus.Approved => "อนุมัติ",
                    DocumentStatus.Rejected => "ไม่อนุมัติ",
                    _ => "รออนุมัติ"
                },
                ApprovalReason = d.ApprovalReason,
                ApprovedAt = d.ApprovedAt,
                CreatedAt = d.CreatedAt,
                ModifiedAt = d.ModifiedAt,
                CreateBy = d.CreateBy,
                ModifiedBy = d.ModifiedBy
            })
            .ToList();
    }

    public async Task<bool> ApproveAsync(ApproveDocumentRequestDto request)
        => await UpdateDocumentsStatusAsync(request.Ids, DocumentStatus.Approved, request.Reason);

    public async Task<bool> RejectAsync(RejectDocumentRequestDto request)
        => await UpdateDocumentsStatusAsync(request.Ids, DocumentStatus.Rejected, request.Reason);

    private async Task<bool> UpdateDocumentsStatusAsync(List<int> ids, DocumentStatus newStatus, string reason)
    {
        if (ids == null || !ids.Any()) return false;

        var documents = new List<Document>();
        foreach (var id in ids)
        {
            var document = await _documentRepo.GetAsync(id);
            if (document == null) continue;

            if (document.Status != DocumentStatus.Pending)
                throw new InvalidOperationException($"Document {id} is not in pending state.");

            document.Status = newStatus;
            document.ApprovalReason = reason;
            document.ApprovedAt = DateTime.UtcNow;
            document.ModifiedAt = DateTime.UtcNow;
            document.ModifiedBy = "User";
            documents.Add(document);
        }

        await _documentRepo.UpdateRangeAsync(documents);
        return true;
    }
}

