using NailBook.Domain.Entities;

namespace NailBook.Application.ServiceCatalog;

public interface IServiceCategoryReader
{
    Task<IReadOnlyList<ServiceCategory>> GetActiveAsync(CancellationToken cancellationToken);
}
