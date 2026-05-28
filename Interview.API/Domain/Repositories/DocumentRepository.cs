using Microsoft.EntityFrameworkCore;
using Domain.Datas;
using Domain.Models;

namespace Domain.Repositories;

public interface IDocumentRepository
{
    Task<List<Document>> ListAsync();
    Task<Document?> GetAsync(int id);
    Task<Document> UpdateAsync(Document document);
    Task<List<Document>> UpdateRangeAsync(List<Document> documents);
}

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Document>> ListAsync()
    {
        return await _context.Documents.ToListAsync();
    }
    public async Task<Document?> GetAsync(int id)
    {
        return await _context.Documents.FindAsync(id);
    }
    public async Task<Document> UpdateAsync(Document document)
    {
        _context.Documents.Update(document);
        await _context.SaveChangesAsync();
        return document;
    }
    public async Task<List<Document>> UpdateRangeAsync(List<Document> documents)
    {
        _context.Documents.UpdateRange(documents);
        await _context.SaveChangesAsync();
        return documents;
    }
}