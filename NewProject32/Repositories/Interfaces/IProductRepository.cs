using NewProject32.Models;

namespace NewProject32.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetProductByNameAsync(string productName, CancellationToken cancellationToken = default);
        Task<Product?> GetProductWithVersionsAsync(Guid productId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Product>> GetAllProductsWithVersionsAsync(CancellationToken cancellationToken = default);
        Task<ProductVersion?> GetVersionByProductAndVersionAsync(Guid productId, string version, CancellationToken cancellationToken = default);
        Task<bool> ProductExistsAsync(string productName, CancellationToken cancellationToken = default);
        Task<bool> VersionExistsAsync(Guid productId, string version, CancellationToken cancellationToken = default);

        Task<Product> AddProductAsync(Product product, CancellationToken cancellationToken = default);
        Task<ProductVersion> AddProductVersionAsync(ProductVersion version, CancellationToken cancellationToken = default);
        Task AddProductVersionsRangeAsync(IEnumerable<ProductVersion> versions, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<IEnumerable<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
        Task<(IEnumerable<ProductVersion> Items, int TotalCount)> GetProductVersionsPagedAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
