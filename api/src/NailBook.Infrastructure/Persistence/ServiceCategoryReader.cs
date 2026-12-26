using Microsoft.EntityFrameworkCore;
using NailBook.Application.ServiceCatalog;
using NailBook.Domain.Entities;

namespace NailBook.Infrastructure.Persistence;

internal sealed class ServiceCategoryReader(NailBookDbContext db) : IServiceCategoryReader
{
    public async Task<IReadOnlyList<ServiceCategory>> GetActiveAsync(CancellationToken cancellationToken) =>
        await db.ServiceCategories
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.SortOrder)
            .ToListAsync(cancellationToken);
}
