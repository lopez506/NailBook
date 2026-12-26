namespace NailBook.Application.ServiceCatalog;

public sealed class GetServiceCategoriesHandler(IServiceCategoryReader reader)
{
    public async Task<IReadOnlyList<ServiceCategoryDto>> HandleAsync(CancellationToken cancellationToken)
    {
        var categories = await reader.GetActiveAsync(cancellationToken);

        return categories
            .Select(category => new ServiceCategoryDto(category.Id, category.Name))
            .ToList();
    }
}
