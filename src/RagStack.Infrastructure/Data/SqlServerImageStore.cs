using Microsoft.EntityFrameworkCore;
using RagStack.Application.Interfaces;
using RagStack.Application.Models;
using RagStack.Domain.Entities;

namespace RagStack.Infrastructure.Data;

// SQL Server-backed image store using EF Core persistence and streaming from memory.
public class SqlServerImageStore : IImageStore
{
    private readonly RagStackDbContext _dbContext;
    private readonly IWorkspaceContext _workspaceContext;

    public SqlServerImageStore(
        RagStackDbContext dbContext,
        IWorkspaceContext workspaceContext)
    {
        _dbContext = dbContext;
        _workspaceContext = workspaceContext;
    }

    public async Task<Guid> SaveAsync(DocumentImage image, CancellationToken ct = default)
    {
        image.WorkspaceId = _workspaceContext.Current.Id;
        _dbContext.DocumentImages.Add(image);
        await _dbContext.SaveChangesAsync(ct);
        return image.Id;
    }

    public Task<DocumentImage?> GetAsync(Guid id, CancellationToken ct = default)
    {
        return _dbContext.DocumentImages
            .FirstOrDefaultAsync(i => i.Id == id && i.WorkspaceId == _workspaceContext.Current.Id, ct);
    }

    public async Task<ImageStreamResult?> GetStreamAsync(Guid id, CancellationToken ct = default)
    {
        var image = await _dbContext.DocumentImages
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (image is null)
        {
            return null;
        }

        var stream = new MemoryStream(image.Data, writable: false);
        return new ImageStreamResult(stream, image.ContentType);
    }

    public async Task DeleteByDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        var images = await _dbContext.DocumentImages
            .Where(i => i.DocumentId == documentId && i.WorkspaceId == _workspaceContext.Current.Id)
            .ToListAsync(ct);

        if (images.Count == 0)
        {
            return;
        }

        _dbContext.DocumentImages.RemoveRange(images);
        await _dbContext.SaveChangesAsync(ct);
    }
}
